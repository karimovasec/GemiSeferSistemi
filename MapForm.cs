using System;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;

namespace GemiSeferSistemi
{
    public partial class MapForm : Form
    {
        public MapForm()
        {
            InitializeComponent();
            ApplyLocalization();
            LoadMap();
        }

        private void ApplyLocalization()
        {
            this.Text = LocalizationManager.GetString("MapTitle");
            btnSimulate.Text = LocalizationManager.GetString("SimulateBtn");
        }

        private async void LoadMap()
        {
            // Set up CoreWebView2
            await webViewMap.EnsureCoreWebView2Async(null);

            string html = @"
<!DOCTYPE html>
<html>
<head>
    <title>Global Vessel Map</title>
    <meta charset=""utf-8"" />
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
    <link rel=""stylesheet"" href=""https://unpkg.com/leaflet@1.9.4/dist/leaflet.css""/>
    <style>
        html, body { height: 100%; margin: 0; padding: 0; }
        #map { height: 100%; width: 100%; background-color: #99b3cc; }
        .ship-popup { font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; font-size: 14px;}
        .ship-popup b { color: #1b263b; }
    </style>
</head>
<body>
    <div id=""map""></div>
    <script src=""https://unpkg.com/leaflet@1.9.4/dist/leaflet.js""></script>
    <script>
        var map = L.map('map').setView([35.9, 14.3], 4); // Mediterranean Center

        // Esri Ocean Basemap (Deniz/Okyanus Haritası)
        L.tileLayer('https://server.arcgisonline.com/ArcGIS/rest/services/Ocean/World_Ocean_Base/MapServer/tile/{z}/{y}/{x}', {
            attribution: 'Tiles &copy; Esri &mdash; Sources: GEBCO, NOAA, CHS, OSU, UNH, CSUMB, National Geographic, DeLorme, NAVTEQ, and Esri',
            maxZoom: 13
        }).addTo(map);

        // Simulated Vessels
        var vessels = [
            { name: 'MSC Gulsun', lat: 36.1, lon: -5.3, type: 'Container Ship', speed: '18.5 knots', dest: 'Rotterdam' },
            { name: 'Ever Given', lat: 29.9, lon: 32.5, type: 'Container Ship', speed: '12.0 knots', dest: 'Felixstowe' },
            { name: 'Seawise Giant', lat: 25.1, lon: 55.2, type: 'Oil Tanker', speed: '10.5 knots', dest: 'Yokohama' },
            { name: 'Symphony of the Seas', lat: 25.7, lon: -80.1, type: 'Cruise Ship', speed: '22.0 knots', dest: 'Miami' },
            { name: 'Maersk Mc-Kinney', lat: 55.6, lon: 12.6, type: 'Container Ship', speed: '19.2 knots', dest: 'Copenhagen' },
            { name: 'Pioneering Spirit', lat: 51.9, lon: 4.1, type: 'Crane Vessel', speed: '11.0 knots', dest: 'North Sea' },
            { name: 'Bosphorus Queen', lat: 41.0, lon: 29.0, type: 'Ferry', speed: '14.0 knots', dest: 'Istanbul' },
            { name: 'Red Sea Explorer', lat: 21.0, lon: 38.0, type: 'Research Vessel', speed: '8.5 knots', dest: 'Jeddah' }
        ];

        // Custom Ship Icon Strategy (using Leaflet default for reliability, but custom popup)
        var shipIcon = L.icon({
            iconUrl: 'https://cdn-icons-png.flaticon.com/512/937/937330.png', 
            iconSize: [24, 24],
            iconAnchor: [12, 12],
            popupAnchor: [0, -12]
        });

        var markers = [];
        vessels.forEach(function(v) {
            var marker = L.marker([v.lat, v.lon], {icon: shipIcon}).addTo(map);
            var popupContent = ""<div class='ship-popup'>"" +
                               ""<b>Gemi Adı:</b> "" + v.name + ""<br>"" +
                               ""<b>Tip:</b> "" + v.type + ""<br>"" +
                               ""<b>Hız:</b> "" + v.speed + ""<br>"" +
                               ""<b>Varış:</b> "" + v.dest +
                               ""</div>"";
            marker.bindPopup(popupContent);
            markers.push({ data: v, marker: marker, directionLat: (Math.random() - 0.5) * 0.3, directionLon: (Math.random() - 0.5) * 0.3 });
        });

        var simInterval = null;
        window.toggleSimulation = function() {
            if (simInterval) {
                clearInterval(simInterval);
                simInterval = null;
            } else {
                simInterval = setInterval(function() {
                    markers.forEach(function(item) {
                        item.data.lat += item.directionLat;
                        item.data.lon += item.directionLon;
                        
                        if(item.data.lat > 80 || item.data.lat < -80) item.directionLat *= -1;
                        if(item.data.lon > 180 || item.data.lon < -180) item.directionLon *= -1;

                        item.marker.setLatLng([item.data.lat, item.data.lon]);
                    });
                }, 500);
            }
        };
    </script>
</body>
</html>
";
            webViewMap.NavigateToString(html);
        }

        private async void btnSimulate_Click(object sender, EventArgs e)
        {
            if (webViewMap != null && webViewMap.CoreWebView2 != null)
            {
                await webViewMap.ExecuteScriptAsync("window.toggleSimulation();");
            }
        }
    }
}
