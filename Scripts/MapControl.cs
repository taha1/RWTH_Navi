using System.Collections;
using System.Collections.Generic;
using Mapbox.Unity.MeshGeneration.Factories;
using UnityEngine;
using UnityEngine.SceneManagement;
using ARLocation;
using ARLocation.MapboxRoutes;
using Mapbox.Unity.Map;
using Mapbox.Utils;
using Unity.VisualScripting;

public class MapControl : MonoBehaviour
{
    
    public AbstractMap map;
    public Camera mapCamera;
    public Texture RenderTexture;
    [Range(100, 800)]
    public int MapSize = 400;
    public int mapLayer;
    public float mapStep = 0.3f;
    public Material mapLineMaterial;
    public float mapLineWidth = 2;

    private GUIStyle slider = new();
    private GUIStyle thumbStyle = new();
    private ARLocationProvider user;
    private GameObject mapRoute;
    private Vector3 lastCameraPosition;

    void Start()
    {
        //Fetch scripts
        user = GameObject.Find("ARLocationRoot").GetComponent<ARLocationProvider>();

        //Initilize map
        map.Initialize(new Vector2d(user.CurrentLocation.ToLocation().Latitude, user.CurrentLocation.ToLocation().Longitude),14);

        //initialise GUI elements
        slider.normal.background = new Texture2D(1, 1);
        thumbStyle.normal.background = new Texture2D(16,16);
        slider.fixedHeight = 5;
        slider.fixedWidth = 1200;
        thumbStyle.fixedHeight = 18;
        thumbStyle.fixedWidth = 18;
    }

    void OnGUI()
    {
        // draw a zoom horizontal slider
        var newZoom = GUI.HorizontalSlider(new Rect(0, Screen.height - 60, Screen.width, 60), map.Zoom, 10, 22, slider, thumbStyle);

        //Zoom in and out depending on slider value
        if (newZoom != map.Zoom)
        {
            map.SetZoom(newZoom);
            map.UpdateMap();
        }

        //Build 2D route in 2D map
        if (GetComponent<SetPath>().storeResponse != null)
        {
            BuildmapRoute(GetComponent<SetPath>().storeResponse);
        }
    } 

    public void BuildmapRoute(RouteResponse response)
    {
        //Fetch coordinates of the first recommended route
        var geoPositions = response.routes[0].geometry;

        //List of vectors to store X and Y world positions
        var mapPositions = new List<Vector2>();

        foreach (var pos in geoPositions.coordinates)
        {
            // Convert geo position coordinates to  X and Y world position coordinates
            var position = map.GeoToWorldPosition(new Mapbox.Utils.Vector2d(pos.Latitude, pos.Longitude), true);
            mapPositions.Add(new Vector2(position.x, position.z));
        }

        if (mapRoute != null)
        {
            mapRoute.Destroy();
        }

        //create new empty map route game object
        mapRoute = new GameObject("map route");
        mapRoute.layer = mapLayer;

        var lineWidth = mapLineWidth * Mathf.Pow(2.0f, map.Zoom - 18);

        //Add mesh component to map route
        var mesh = mapRoute.AddComponent<MeshFilter>().mesh;

        //Build and render map route game object
        BuildLine(mapPositions, mesh, lineWidth);

        //Add material to map route 
        var meshRenderer = mapRoute.AddComponent<MeshRenderer>();
        meshRenderer.sharedMaterial = mapLineMaterial;
    }

    void Update()
    {
        //Set user location as center of the 2D map
        map.SetCenterLatitudeLongitude(new Vector2d(user.CurrentLocation.ToLocation().Latitude, user.CurrentLocation.ToLocation().Longitude));

        //align map camera with current user location
        var position = map.GeoToWorldPosition(new Vector2d(user.CurrentLocation.ToLocation().Latitude, user.CurrentLocation.ToLocation().Longitude), true);
        mapCamera.transform.position = new Vector3(position.x, mapCamera.transform.position.y, position.z);

        //Rotate 2D map camera according to AR camera rotation
        var currentCameraPosition = Camera.main.transform.position;
        var arLocationRootAngle = ARLocationManager.Instance.gameObject.transform.localEulerAngles.y;
        var currentCameraAngle = Camera.main.transform.localEulerAngles.y;
        var mapAngle = currentCameraAngle - arLocationRootAngle;

        mapCamera.transform.eulerAngles = new Vector3(90, mapAngle, 0);

        //Update map according to camera position
        if ((currentCameraPosition - lastCameraPosition).magnitude < mapStep)
        {
            return;
        }

        lastCameraPosition = currentCameraPosition;

        map.UpdateMap();
    }

    static Vector3 ConvertV2ToV3(Vector2 vector)
    {
        return new Vector3(vector.x, 0, vector.y);
    } 

    public static void BuildLine(List<Vector2> points, Mesh mesh, float width)
    {
        // Lists to store vertices and indices of the mesh
        var vertices = new List<Vector3>();
        var indices = new List<int>();

        // Iterate through each pair of consecutive points to create line segments
        for (var i = 0; i < points.Count - 1; i += 1)
        {
            // Calculate normalized direction of the line segment
            var seg = (points[i + 1] - points[i]).normalized;

            // Calculate perpendicular vector to the line segment
            var pseg = new Vector2(-seg.y, seg.x);

            // Calculate left and right points for the start of the line segment based on width
            var segStartLeft = points[i] - pseg * width;
            var segStartRight = points[i] + pseg * width;

            // Add vertices for the left and right points of segment start
            vertices.Add(ConvertV2ToV3(segStartLeft));
            vertices.Add(ConvertV2ToV3(segStartRight));

            // Calculate points for the end of the line segment
            var segEndLeft = segStartLeft + (points[i + 1] - points[i]).magnitude * seg;
            var segEndRight = segStartRight + (points[i + 1] - points[i]).magnitude * seg;

            // Add vertices for the left and right points of segment end
            vertices.Add(ConvertV2ToV3(segEndLeft));
            vertices.Add(ConvertV2ToV3(segEndRight));

            // Add indices for the two triangles forming the quadrilateral
            indices.AddRange(new int[] { i * 4, i * 4 + 1, i * 4 + 2, i * 4 + 1, i * 4 + 3, i * 4 + 2 });
        }

        // Clear the mesh and set the new vertices and indices
        mesh.Clear();
        mesh.SetVertices(vertices);
        mesh.SetIndices(indices.ToArray(), MeshTopology.Triangles, 0);
    } 

}

