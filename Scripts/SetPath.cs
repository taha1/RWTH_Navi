using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using ARLocation;
using TMPro;
using ARLocation.MapboxRoutes;
using System.Collections.Generic;

    public class SetPath : MonoBehaviour
    {
        private MapboxApi mapboxApi;
        private Location currentUserLocation;
        private Location destinationLocation;
        private ARLocationProvider user;
        private SearchMenu dest;
        private MapControl mapControl;
        private MapboxRoute route;

        public Button searchButton;
        public TMP_Dropdown searchResultsDropdown;
        public RouteResponse storeResponse;

        void Start()
        {
            // Setting mapbox Token
            string mapboxApiKey = "pk.eyJ1IjoidGFoYTI2IiwiYSI6ImNscDB4ZHRweTBmMmcya3M2dWFqNWZhc2kifQ.MynD3Gc8gbV7B7nqDgbP1Q";

            mapboxApi = new MapboxApi(mapboxApiKey);

            //fetch relevant scripts
            route = GameObject.Find("Mapbox Route").GetComponent<MapboxRoute>();
            user = GameObject.Find("ARLocationRoot").GetComponent<ARLocationProvider>();
            dest = GetComponent<SearchMenu>();
            mapControl = GetComponent<MapControl>();

         searchResultsDropdown.onValueChanged.AddListener(delegate
        {
            GetRouteResponse();
        }); 
    }

       public void GetRouteResponse()
        {
        //get coordinates of selected destination
        dest.GetCoordinatesData();

        //get current user location
        currentUserLocation = user.CurrentLocation.ToLocation();

        //get destination coordinates
        destinationLocation = dest.getselectedLocation();

            StartCoroutine(QueryRouteForUser());
        }

        IEnumerator QueryRouteForUser()
        {

            // Calling QueryRoute function in MapboxAPI to get RouteResponse
            yield return mapboxApi.QueryRoute(currentUserLocation, destinationLocation, alternatives: false, verbose: true);

            HandleRouteResponse();
        }

        void HandleRouteResponse()
        {
            // Get our route response using mapboxApi.QueryRouteResult
            RouteResponse routeResponse = mapboxApi.QueryRouteResult;

            if (routeResponse != null)
            {
                // Use it to start building our AR route
                route.BuildRoute(routeResponse);

                //store route response
                storeResponse = routeResponse;

               //build 2D map route
                mapControl.BuildmapRoute(routeResponse);
            }
            else
            {
                // throw Request error
                Debug.LogError("No available Route Response");
            }
        }
    }