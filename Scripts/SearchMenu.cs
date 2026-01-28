using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ARLocation;
using Mapbox.Geocoding;
using Mapbox.Utils;
using ARLocation.MapboxRoutes;
using TMPro;
using Mapbox.Directions;
using UnityEngine.SceneManagement;
using UnityEditor;

public class SearchMenu : MonoBehaviour
{
    public TMP_InputField searchInput;
    public TMP_Dropdown searchResultsDropdown;
    public TMP_Dropdown.OptionData destination;
    public Button searchButton;
    public Button Menu;
    public Location selectedLocation;

    private MapboxApi mapboxApi;
    private List<GeocodingFeature> searchResults;
    private SetPath setpath;


    void Start()
    {
        // Set your Mapbox API key here
        string mapboxApiKey = "pk.eyJ1IjoidGFoYTI2IiwiYSI6ImNscDB4ZHRweTBmMmcya3M2dWFqNWZhc2kifQ.MynD3Gc8gbV7B7nqDgbP1Q";

        //fetch scripts
        setpath = GetComponent<SetPath>();

        mapboxApi = new MapboxApi(mapboxApiKey);
        searchButton.onClick.AddListener(PerformSearch);

        Menu.onClick.AddListener(loadMenu);

    }
    //get method
    public Location getselectedLocation()
    {
        return selectedLocation;
    }

    void loadMenu()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 1); // Load Menu scene
    }

    public void PerformSearch()
    {
        string query = searchInput.text;
        StartCoroutine(QueryLocalCoroutine(query));
    }

    private IEnumerator QueryLocalCoroutine(string query)
    {
        yield return StartCoroutine(mapboxApi.QueryLocal(query));

        HandleGeocodingResponse();
    }

    private void HandleGeocodingResponse()
    {
        //clear dropdown menu
        searchResultsDropdown.ClearOptions();

        searchResults = mapboxApi.QueryLocalResult.features;

        List<string> resultNames = new();

        foreach (GeocodingFeature feature in searchResults)
        {
            resultNames.Add(feature.place_name);
        }

        //show list of options
        searchResultsDropdown.AddOptions(resultNames);

        //Build default path of first default selected path in dropdown menu
        setpath.GetRouteResponse();
    }

    public void GetCoordinatesData()
    {
        int selectedIndex = searchResultsDropdown.value;

        if (selectedIndex >= 0 && selectedIndex < searchResults.Count)
        {
            GeocodingFeature selectedFeature = searchResults[selectedIndex];

            List<Location> coordinates = selectedFeature.geometry.coordinates;

            foreach (Location coordinate in coordinates)
            {
                //retrieve coordinate data from selected loation in dropdown menu
                selectedLocation.Latitude = coordinate.Latitude;
                selectedLocation.Longitude = coordinate.Longitude;
                selectedLocation.Altitude = coordinate.Altitude;

                //showcase selected location coordinates in the console
                Debug.Log("Selected Location: " + coordinate.Latitude + ", " + coordinate.Longitude);
            } 
        }
    }
}