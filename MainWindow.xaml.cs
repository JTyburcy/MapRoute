
using BruTile;
using BruTile.Predefined;
using BruTile.Web;
using MapRoute.Form_Rendering;
using MapRoute.Map_Generator;
using MapRoute.Map_Generator.NetworkCoverage.Abstractions;
using MapRoute.Map_Generator.NetworkCoverage.Core;
using MapRoute.Map_Generator.NetworkCoverage.Providers;
using MapRoute.POI_Generator.Assets;
using MapRoute.POI_Generator.Models;
using MapRoute.POI_Generator.Services;
using MapRoute.POI_Generator.UI;
using Mapsui.Providers;
using Mapsui.Tiling.Layers;
using Microsoft.Windows.Themes;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;



namespace MapRoute
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    /// 


    public partial class MainWindow : Window
    {
        private readonly IMap _mapProvider;
        private readonly IWindowsStateManager _windowsState;
        private readonly IPoiLayerService _poiLayerService;
        private readonly IPoiCheckboxBinder _poiBinder;
        private NetworkOverlayManager? _coverageManager;
        private readonly Dictionary<string, INetworkProvider> _coverageProviders = new();
        private INetworkProvider? _selectedCoverageProvider;

        public MainWindow()
        {
            _mapProvider = new Map();
            _poiLayerService = new PoiLayerService(new PoiIconProvider());
            _windowsState = new WindowsStateManager();
            _poiBinder = new PoiCheckboxBinder();
            _windowsState.Attach(this);

            InitializeComponent();
            MapInitialization();
            _poiLayerService.Attach(MapControl);
            _poiLayerService.MapWidget(true);

            _poiBinder.Bind(new Dictionary<CheckBox, PoiType>
            {
                { CbXE, PoiType.CbXE },
                { CbXF, PoiType.CbXF },
                { CbXG, PoiType.CbXG },
                { CbXQ, PoiType.CbXQ },
                { CbXR, PoiType.CbXR },
                { CbXT, PoiType.CbXT },
                { CbXW, PoiType.CbXW },
                { CbXX, PoiType.CbXX },
                { CbXZ, PoiType.CbXZ },
            });

            AddTestPois();
            _coverageManager = new NetworkOverlayManager(MapControl);

            var providers = new INetworkProvider[]
            {
                new SoftBankProvider(),
                new DocomoProvider(),
                new KddiProvider(),
                new RakutenMobileProvider(),
            };
            foreach (var p in providers) _coverageProviders[p.Id] = p;
            _selectedCoverageProvider = _coverageProviders[NetworkProviderId.SoftBank];
        }

        #region Windows State
        private void MinimizeWindow_Click(object sender, RoutedEventArgs e)
        {
            _windowsState.MinimizeApplication();
        }

        private void MaximizeWindow_Click(object sender, RoutedEventArgs e)
        {
            _windowsState.MaximizeApplication();
        }

        private void CloseWindow_Click(object sender, RoutedEventArgs e)
        {
            _windowsState.CloseApplication();
        }

        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2)
            {
                _windowsState.MaximizeApplication();
                return;
            }

            if (e.ButtonState == MouseButtonState.Pressed)
                DragMove();
        }

        #endregion

        #region Map Initialization and Source Change

        private void MapInitialization()
        {
           MapControl.Map = _mapProvider.MapProviderIni();
        }

        private void MapProvider_Checked(object sender, RoutedEventArgs e)
        {
        
             if (sender is not RadioButton rb) 
                return;
             if (rb.Tag is not string tag) 
                return;

             if (!Enum.TryParse<MapStyle>(tag, out var style))
                 return;

             SwitchBaseLayer(style);

        }

        private void SwitchBaseLayer(MapStyle style)
        {
            if(MapControl == null)
                return;

            MapControl.Map.Layers.Remove(MapControl.Map.Layers.First());
            MapControl.Map.Layers.Insert(0, _mapProvider.MapLayerSwitch(style));
        }

        #endregion


        private void PoiVisibility_Changed(object sender, RoutedEventArgs e)
        {
            if (sender is not CheckBox cb) 
                return;

            if (!_poiBinder.TryResolve(cb, out var type)) 
                return;

            _poiLayerService.SetPoiTypeVisible(type, cb.IsChecked == true);
        }

        private void ShowAllPoi_Layer(object sender, RoutedEventArgs e)
        {
           
            // _poiLayerService.ShowAll();
        }


        private void NetworkCoverage_Changed(object sender, RoutedEventArgs e)
        {
            ApplyCoverageUiState();
        }

        private void CoverageProvider_Changed(object sender, RoutedEventArgs e)
        {
            if (MapControl?.Map == null)
                return;

            if (RbCoverageSoftBank?.IsChecked == true) 
                _selectedCoverageProvider = _coverageProviders[NetworkProviderId.SoftBank];
            else if (RbCoverageDocomo?.IsChecked == true) 
                _selectedCoverageProvider = _coverageProviders[NetworkProviderId.DoCoMo];
            else if (RbCoverageKddi?.IsChecked == true) 
                _selectedCoverageProvider = _coverageProviders[NetworkProviderId.KDDI];
            else if (RbCoverageRakuten?.IsChecked == true) 
                _selectedCoverageProvider = _coverageProviders[NetworkProviderId.Rakuten];

            ApplyCoverageUiState();
        }

        private void ApplyCoverageUiState()
        {
            if (MapControl?.Map == null || _coverageManager == null) return;

            if (CbNetworkCoverageEnabled?.IsChecked != true)
            {
                _coverageManager.Disable();
                MapControl.Refresh();
                return;
            }

            if (_selectedCoverageProvider == null) return;

            _coverageManager.EnableOrUpdate(_selectedCoverageProvider, opacity: 0.35);
            MapControl.Refresh();
        }

        // TEST 
        private void AddUqTintedLayer(string layerKey, string layerName, byte r, byte g, byte b,double optical, float alphaBoost = 1.3f, int layerNumber = 1)
        {/*
            if (MapControl?.Map == null) return;

            var source = new TintPngHttpTileSource(
                name: layerName,
                urlBuilder: t =>
                {
                    var z = t.Index.Level;
                    var x = t.Index.Col;
                    var y = t.Index.Row;
                    return $"https://area.uqcom.jp/api3/{layerKey}/{z}/{x}/{y}.png";
                },
                r: r, g: g, b: b,
                alphaBoost: alphaBoost
            );

            var layer = new Mapsui.Tiling.Layers.TileLayer(source)
            {
                Name = layerName,
                Opacity = optical,
                Enabled = true
            };

            var old = MapControl.Map.Layers.FirstOrDefault(l => l.Name == layerName);
            if (old != null) MapControl.Map.Layers.Remove(old);

            MapControl.Map.Layers.Insert(Math.Min(layerNumber, MapControl.Map.Layers.Count), layer);
            MapControl.Refresh();*/
        }


        private void AU()
        {
            /*

            AddUqTintedLayer("SEA", "AU SEA", r: 204, g: 255, b: 255, 1, alphaBoost: 2f, 1);
            AddUqTintedLayer("4G_800_ONLY", "AU 4G_800_ONLY", r: 255, g: 240, b: 127, 0.5, alphaBoost: 1.5f, 2);
            AddUqTintedLayer("4G_800", "AU 4G_800", r: 255, g: 240, b: 127, 0.5, alphaBoost: 1.5f, 3);
            AddUqTintedLayer("4G_17", "AU 4G_4G_17", r: 255, g: 240, b: 127, 0.5, alphaBoost: 1.5f, 4);
            AddUqTintedLayer("5G_NR_35", "AU 5G_NR_35", r: 255, g: 161, b: 0, 0.5, alphaBoost: 1.5f, 5);
            AddUqTintedLayer("5G_NR_700", "AU 5G_NR_700", r: 255, g: 161, b: 0, 0.5, alphaBoost: 1.5f, 6);
            AddUqTintedLayer("5G_SUB6", "AU 5G_SUB6", r: 255, g: 64, b: 64, 0.5, alphaBoost: 1.5f, 7);

            var bs = MapControl.Map.Layers.Get(0);
            MapControl.Map.Layers.Remove(bs);
            bs.Opacity = 0.6;
            MapControl.Map.Layers.Insert(8, bs);*/
        }



        private void AddTestPois()
        {
            const double baseLat = 35.6895;
            const double baseLon = 139.6917;

            var offsets = new (double dLat, double dLon)[]
            {
        ( 0.0000,  0.0000),
        ( 0.0060,  0.0040),
        (-0.0050,  0.0070),
        ( 0.0040, -0.0060),
        (-0.0070, -0.0040),
        ( 0.0080,  0.0100),
        (-0.0100,  0.0020),
        ( 0.0020, -0.0110),
        ( 0.0110, -0.0020),
            };

            var types = Enum.GetValues<PoiType>();

            for (int i = 0; i < types.Length; i++)
            {
                var t = types[i];
                var (dLat, dLon) = offsets[i % offsets.Length];

                _poiLayerService.AddPoi(new PoiData(
                    Type: t,
                    Lat: baseLat + dLat,
                    Lon: baseLon + dLon,
                    Label: t.ToString().ToUpperInvariant()
                ));
            }

            _poiLayerService.FitToAllPois();

        }

    }

   

}