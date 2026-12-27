using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using Ivo.Core;

namespace Ivo;

public partial class MainWindow
{
    string marketplaceQuery = "";
    string marketplaceCategory = "All";
    bool marketplaceInstalledView;
    bool marketplaceFiltersOpen;
    bool marketplaceModelUi;
    string marketplaceModelSource = "All";
    string marketplaceFilter = "All";
    string marketplaceSort = "Recommended";
    bool marketplaceKeysHooked;
    string? modelPreviewFile;
    readonly Dictionary<string, ModelDownload> modelDownloads = new(StringComparer.OrdinalIgnoreCase);

    sealed class ModelDownload
    {
        public readonly CancellationTokenSource Cts = new();
        public double Progress;
        public Action? Changed;
    }
    HardwareSnapshot? marketplaceHardware;

    static readonly string[] MarketplaceFilterOptions = ["All", "Fits this PC"];
    static readonly string[] MarketplaceSortOptions = ["Recommended", "Name", "Size", "Speed"];

    static readonly (string Name, string Icon, CapabilityKind? Kind)[] MarketplaceCategoryOptions =
    [
        ("All", "\uE8A9", null),
        ("AI Models", "\uE8F1", CapabilityKind.Model),
        ("Voice", "\uE720", CapabilityKind.Voice),
        ("Plugins", "\uE71D", CapabilityKind.Plugin),
        ("MCP & APIs", "\uE8A7", CapabilityKind.McpServer),
        ("Agents", "\uE99A", CapabilityKind.Agent),
        ("Workflows", "\uE73A", CapabilityKind.Utility),
        ("CLI Tools", "\uE756", CapabilityKind.CliTool),
    ];

    void MarketplaceHardwareScan_Click(object sender, RoutedEventArgs e)
    {
        marketplaceHardware = HardwareCompatibility.Scan(refresh: true);
        UpdateMarketplaceHardwareSummary();
        DrawMarketplace();
    }

    void UpdateMarketplaceHardwareSummary()
    {
        if (MarketplaceHardwareSummary == null || marketplaceHardware is not { } hardware) return;
        var freeMemory = hardware.AvailableMemoryBytes is { } available
            ? $"{available / 1024d / 1024 / 1024:0.#} GB free"
            : "free RAM unknown";
        var freeDisk = hardware.DiskSpaceVerified
            ? $"{hardware.AvailableDiskBytes / 1024d / 1024 / 1024:0.#} GB free disk"
            : "free disk unknown";
        MarketplaceHardwareSummary.Text =
            $"{hardware.TotalMemoryBytes / 1024d / 1024 / 1024:0.#} GB RAM ({freeMemory}) · " +
            $"{hardware.LogicalCores} CPU cores · {freeDisk}" +
            (hardware.HasKnownGpu ? $" · {hardware.GpuName}" : "");
    }

    void DrawMarketplace()
    {
        if (MarketplaceModeCards == null || MarketplaceResults == null) return;

        if (!marketplaceKeysHooked && MarketplaceSearch != null)
        {
            marketplaceKeysHooked = true;
            MarketplaceSearch.KeyDown += (_, e) =>
            {
                if (e.Key != Key.Escape || MarketplaceSearch.Text.Length == 0) return;
                MarketplaceSearch.Clear();
                e.Handled = true;
            };
        }

        // "category:model-*" entries are shortcuts, not resources, so they are never listed.
        var catalog = CapabilityCatalog.Build(S)
            .Where(x => !x.Id.StartsWith("category:model-", StringComparison.Ordinal))
            .ToList();
        var showModelToolbar = marketplaceCategory == "AI Models";
        marketplaceModelUi = showModelToolbar && !marketplaceInstalledView;

        DrawMarketplaceModes(catalog);
        DrawMarketplaceCategories(catalog);

        MarketplaceHardwareBanner.Visibility = showModelToolbar ? Visibility.Visible : Visibility.Collapsed;
        MarketplaceModelBrowser.Visibility = showModelToolbar ? Visibility.Visible : Visibility.Collapsed;
        MarketplaceFilterButton.Visibility = showModelToolbar ? Visibility.Collapsed : Visibility.Visible;
        MarketplaceFiltersPanel.Visibility = !showModelToolbar && marketplaceFiltersOpen ? Visibility.Visible : Visibility.Collapsed;

        if (showModelToolbar)
        {
            marketplaceHardware ??= HardwareCompatibility.Scan();
            UpdateMarketplaceHardwareSummary();
            DrawMarketplaceModelControls();
        }

        var shown = catalog.Where(x => InMarketplaceView(x, marketplaceInstalledView) && InMarketplaceCategory(x, marketplaceCategory));

        if (showModelToolbar)
        {
            if (marketplaceModelSource != "All")
                shown = shown.Where(x => x.Local == (marketplaceModelSource == "Local"));
            if (marketplaceModelUi && marketplaceFilter == "Fits this PC")
                shown = shown.Where(x => !x.Local || MarketplaceOffer(x) is not { } offer || MarketplaceCompatibility(offer).Compatible);
        }
        else if (MarketplaceLocalOnly?.IsChecked == true)
        {
            shown = shown.Where(x => x.Local);
        }

        var terms = marketplaceQuery.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (terms.Length > 0)
            shown = shown.Where(x =>
            {
                var haystack = $"{x.Name} {x.Description} {x.Publisher} {string.Join(' ', x.Capabilities ?? [])}";
                return terms.All(t => haystack.Contains(t, StringComparison.OrdinalIgnoreCase));
            });

        var items = SortMarketplaceItems(shown.ToList());

        MarketplaceResultsTitle.Text = marketplaceCategory == "All"
            ? (marketplaceInstalledView ? "Installed" : "Discover")
            : marketplaceCategory;
        MarketplaceResultsCount.Text = items.Count == 0 ? "" : $"{items.Count} {(items.Count == 1 ? "result" : "results")}";

        MarketplaceResults.Children.Clear();
        if (items.Count == 0)
        {
            MarketplaceResults.Children.Add(BuildMarketplaceEmptyState(catalog));
            return;
        }

        string? group = null;
        foreach (var item in items)
        {
            if (marketplaceSort == "Recommended")
            {
                var next = MarketplaceGroup(item);
                if (next != group)
                {
                    var header = new TextBlock { Text = group = next, FontSize = 12, FontWeight = FontWeights.SemiBold, Margin = new Thickness(10, 14, 0, 4) };
                    header.SetResourceReference(TextBlock.ForegroundProperty, "Dim");
                    MarketplaceResults.Children.Add(header);
                }
            }
            MarketplaceResults.Children.Add(MarketplaceResourceCard(item));
        }
    }

    static bool InMarketplaceView(CapabilityItem item, bool installedView) =>
        installedView ? item.Installed : !item.Installed || item.Kind == CapabilityKind.Model;

    static bool InMarketplaceCategory(CapabilityItem item, string category) => category switch
    {
        "All" => true,
        "MCP & APIs" => item.Kind is CapabilityKind.McpServer or CapabilityKind.Integration,
        _ => item.Kind == MarketplaceCategoryOptions.First(x => x.Name == category).Kind
    };

    string MarketplaceGroup(CapabilityItem item)
    {
        if (marketplaceCategory != "AI Models")
            return item.Kind switch
            {
                CapabilityKind.Model => "AI models",
                CapabilityKind.Voice => "Voice",
                CapabilityKind.Plugin => "Plugins",
                CapabilityKind.McpServer or CapabilityKind.Integration => "MCP and APIs",
                CapabilityKind.Agent => "Agents",
                CapabilityKind.Utility => "Workflows",
                CapabilityKind.CliTool => "CLI tools",
                _ => "Skills and more"
            };
        if (item.Installed) return "Ready to use";
        return MarketplaceOffer(item) is { } offer && MarketplaceCompatibility(offer).Compatible
            ? "Fits this PC" : "Other models";
    }

    List<CapabilityItem> SortMarketplaceItems(List<CapabilityItem> items)
    {
        if (marketplaceCategory == "AI Models" && marketplaceSort is "Size" or "Speed")
            return SortModelItems(items);

        var byName = items.OrderBy(x => x.Name, StringComparer.OrdinalIgnoreCase);
        if (marketplaceSort != "Recommended") return byName.ToList();

        // Keep each group together: rank groups first, then the active model, then names.
        return byName
            .OrderBy(x => MarketplaceGroup(x) switch { "Ready to use" => 0, "Fits this PC" => 1, "Other models" => 2, _ => 3 })
            .ThenBy(MarketplaceGroup)
            .ThenByDescending(IsActiveLocalModel)
            .ThenBy(x => x.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    FrameworkElement BuildMarketplaceEmptyState(IReadOnlyList<CapabilityItem> catalog)
    {
        var filtered = !string.IsNullOrWhiteSpace(marketplaceQuery)
            || marketplaceModelSource != "All" && marketplaceCategory == "AI Models"
            || marketplaceModelUi && marketplaceFilter != "All"
            || marketplaceCategory != "AI Models" && MarketplaceLocalOnly?.IsChecked == true;
        var noCloudModels = marketplaceCategory == "AI Models" && marketplaceModelSource == "Cloud"
            && !catalog.Any(x => x.Kind == CapabilityKind.Model && !x.Local);

        var message = noCloudModels
            ? "No cloud models yet. Add a provider under Settings → API keys."
            : filtered ? "Nothing matches your search or filters."
            : marketplaceInstalledView ? "Nothing installed here yet. Open Discover to see what's available."
            : "Nothing to add in this category.";

        var text = new TextBlock { Text = message, TextWrapping = TextWrapping.Wrap, FontSize = 12.5, TextAlignment = TextAlignment.Center };
        text.SetResourceReference(TextBlock.ForegroundProperty, "Dim");
        var stack = new StackPanel { Margin = new Thickness(20, 32, 20, 32) };
        stack.Children.Add(text);

        if (filtered)
        {
            var clear = new Button { Content = "Clear filters", Padding = new Thickness(12, 5, 12, 5), Margin = new Thickness(0, 10, 0, 0), HorizontalAlignment = HorizontalAlignment.Center };
            clear.Click += MarketplaceReset_Click;
            stack.Children.Add(clear);
        }
        return stack;
    }

    void DrawMarketplaceModelControls()
    {
        MarketplaceSourceChoices.Children.Clear();
        AddSource("All", "\uE774", 0);
        AddSource("Local", "\uE7F4", 1);
        AddSource("Cloud", "\uE753", 2);

        if (MarketplaceFilterChoice.Items.Count == 0)
            foreach (var option in MarketplaceFilterOptions) MarketplaceFilterChoice.Items.Add(option);
        if (MarketplaceSort.Items.Count == 0)
            foreach (var option in MarketplaceSortOptions) MarketplaceSort.Items.Add(option);

        MarketplaceFilterChoice.IsEnabled = !marketplaceInstalledView;
        MarketplaceFilterChoice.SelectedItem = marketplaceFilter;
        MarketplaceSort.SelectedItem = marketplaceSort;

        void AddSource(string source, string icon, int column)
        {
            var btn = CreateSegmentButton(source, icon, marketplaceModelSource == source, column < 2 ? 14 : 0);
            Grid.SetColumn(btn, column);
            btn.Click += (_, _) => { marketplaceModelSource = source; DrawMarketplace(); };
            MarketplaceSourceChoices.Children.Add(btn);
        }
    }

    IvoModel.Offer? MarketplaceOffer(CapabilityItem item) =>
        item.Id.StartsWith("ivo-model:", StringComparison.Ordinal)
            ? IvoModel.Catalog.FirstOrDefault(x => item.Id == $"ivo-model:{x.File}")
            : null;

    bool IsActiveLocalModel(CapabilityItem item)
    {
        if (MarketplaceOffer(item) is not { } offer) return false;
        var file = System.IO.Path.Combine(IvoModel.Dir, offer.File);
        return IvoModel.Using && IvoModel.File.Equals(file, StringComparison.OrdinalIgnoreCase);
    }

    CompatibilityResult MarketplaceCompatibility(IvoModel.Offer offer)
    {
        marketplaceHardware ??= HardwareCompatibility.Scan();
        var installed = System.IO.File.Exists(System.IO.Path.Combine(IvoModel.Dir, offer.File));
        var estimate = new ModelRequirements(
            (long)(offer.MemoryGb * 1024 * 1024 * 1024),
            installed ? 0 : (long)(offer.SizeMb * 1024 * 1024),
            RequiredCores: offer.Cores);
        return HardwareCompatibility.Evaluate(marketplaceHardware, estimate);
    }

    List<CapabilityItem> SortModelItems(List<CapabilityItem> items)
    {
        return marketplaceSort switch
        {
            "Size" => items.OrderBy(x => MarketplaceOffer(x)?.SizeMb ?? double.MaxValue)
                .ThenBy(x => x.Name, StringComparer.OrdinalIgnoreCase).ToList(),
            "Speed" => items.OrderBy(x => SpeedRank(MarketplaceOffer(x)?.Speed))
                .ThenBy(x => MarketplaceOffer(x)?.Cores ?? int.MaxValue)
                .ThenBy(x => x.Name, StringComparer.OrdinalIgnoreCase).ToList(),
            _ => items.OrderByDescending(IsActiveLocalModel)
                .ThenBy(x => x.Name, StringComparer.OrdinalIgnoreCase).ToList()
        };

        static int SpeedRank(string? speed) => speed?.Split('·')[0].Trim().ToLowerInvariant() switch
        {
            "instant" => 0,
            "very fast" => 1,
            "fastest of the useful ones" => 2,
            "fast" => 3,
            "steady" => 4,
            "slow" => 5,
            "very slow on a laptop" => 6,
            "workstation only" => 7,
            _ => int.MaxValue
        };
    }

    void MarketplaceReset_Click(object sender, RoutedEventArgs e)
    {
        marketplaceModelSource = "All";
        marketplaceFilter = "All";
        marketplaceSort = "Recommended";
        marketplaceFiltersOpen = false;
        marketplaceQuery = "";
        if (MarketplaceSearch != null && MarketplaceSearch.Text.Length > 0) MarketplaceSearch.Clear();
        if (MarketplaceLocalOnly != null) MarketplaceLocalOnly.IsChecked = false;
        DrawMarketplace();
    }

    void MarketplaceSearchClear_Click(object sender, RoutedEventArgs e)
    {
        MarketplaceSearch.Clear();
        MarketplaceSearch.Focus();
    }

    void MarketplaceFilterChoice_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (MarketplaceFilterChoice?.SelectedItem is not string selected || selected == marketplaceFilter) return;
        marketplaceFilter = selected;
        if (section == "marketplace") DrawMarketplace();
    }

    void MarketplaceSort_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (MarketplaceSort?.SelectedItem is not string selected || selected == marketplaceSort) return;
        marketplaceSort = selected;
        if (section == "marketplace") DrawMarketplace();
    }

    void DrawMarketplaceModes(IReadOnlyList<CapabilityItem> catalog)
    {
        MarketplaceModeCards.Children.Clear();
        AddMode("Discover", "\uE773", installed: false, column: 0);
        AddMode("Installed", "\uE8B7", installed: true, column: 1);

        void AddMode(string title, string icon, bool installed, int column)
        {
            var count = catalog.Count(x => InMarketplaceView(x, installed));
            var btn = CreateSegmentButton($"{title}  {count}", icon, installed == marketplaceInstalledView, column == 0 ? 18 : 0);
            Grid.SetColumn(btn, column);
            btn.Click += (_, _) => { marketplaceInstalledView = installed; DrawMarketplace(); };
            MarketplaceModeCards.Children.Add(btn);
        }
    }

    // A flat tab: text with an accent underline when selected.
    Button CreateSegmentButton(string label, string iconGlyph, bool selected, double rightMargin)
    {
        var glyph = new TextBlock { Text = iconGlyph, FontFamily = App.IconFont, FontSize = 12.5, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 6, 0) };
        glyph.SetResourceReference(TextBlock.ForegroundProperty, selected ? "MarketplaceAccent" : "Dim");
        var text = new TextBlock { Text = label, FontSize = 12.5, FontWeight = selected ? FontWeights.SemiBold : FontWeights.Normal, VerticalAlignment = VerticalAlignment.Center };
        text.SetResourceReference(TextBlock.ForegroundProperty, selected ? "Fg" : "Dim");

        var button = new Button
        {
            Content = new StackPanel { Orientation = Orientation.Horizontal, Children = { glyph, text } },
            Template = MarketplaceTabTemplate,
            Padding = new Thickness(2, 6, 2, 7),
            Margin = new Thickness(0, 0, rightMargin, 4),
            BorderThickness = new Thickness(0, 0, 0, 2),
            Background = Brushes.Transparent,
            BorderBrush = selected ? (Brush)FindResource("MarketplaceAccent") : Brushes.Transparent,
            Cursor = Cursors.Hand
        };
        System.Windows.Automation.AutomationProperties.SetName(button, selected ? $"{label}, selected" : label);
        return button;
    }

    static readonly ControlTemplate MarketplaceTabTemplate = (ControlTemplate)System.Windows.Markup.XamlReader.Parse(
        """
        <ControlTemplate xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation" TargetType="Button">
          <Border x:Name="box" xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                  Background="{TemplateBinding Background}" BorderBrush="{TemplateBinding BorderBrush}"
                  BorderThickness="{TemplateBinding BorderThickness}" Padding="{TemplateBinding Padding}">
            <ContentPresenter/>
          </Border>
          <ControlTemplate.Triggers>
            <Trigger Property="IsMouseOver" Value="True"><Setter TargetName="box" Property="Opacity" Value="0.75"/></Trigger>
          </ControlTemplate.Triggers>
        </ControlTemplate>
        """);

    void DrawMarketplaceCategories(IReadOnlyList<CapabilityItem> catalog)
    {
        MarketplaceCategoriesPanel.Children.Clear();
        foreach (var category in MarketplaceCategoryOptions)
        {
            var count = catalog.Count(x => InMarketplaceView(x, marketplaceInstalledView) && InMarketplaceCategory(x, category.Name));
            var selected = marketplaceCategory == category.Name;
            if (count == 0 && !selected && category.Name != "All") continue;

            var button = CreateSegmentButton(category.Name, category.Icon, selected, 18);
            button.ToolTip = $"{count} {(count == 1 ? "result" : "results")}";
            button.Click += (_, _) => { marketplaceCategory = category.Name; DrawMarketplace(); };
            MarketplaceCategoriesPanel.Children.Add(button);
        }
    }

    SolidColorBrush MarketplaceTint(byte alpha)
    {
        var color = ((SolidColorBrush)FindResource("MarketplaceAccent")).Color;
        return new SolidColorBrush(Color.FromArgb(alpha, color.R, color.G, color.B));
    }

    static SolidColorBrush MarketplaceKindColor(CapabilityKind? kind)
    {
        var color = kind switch
        {
            CapabilityKind.Model => "#5798C6",
            CapabilityKind.Voice => "#B77D3F",
            CapabilityKind.Plugin => "#C27D50",
            CapabilityKind.Integration or CapabilityKind.McpServer => "#4D9298",
            CapabilityKind.Agent => "#4C966D",
            CapabilityKind.CliTool => "#71869A",
            CapabilityKind.Utility => "#A58A4A",
            CapabilityKind.Skill => "#9B8061",
            _ => "#5799A4"
        };
        return new SolidColorBrush((Color)ColorConverter.ConvertFromString(color));
    }

    FrameworkElement MarketplaceResourceCard(CapabilityItem item)
    {
        var offer = MarketplaceOffer(item);
        var isModel = item.Kind == CapabilityKind.Model && !item.Id.StartsWith("category:model-", StringComparison.Ordinal);
        var compatibility = offer is null ? null : MarketplaceCompatibility(offer);
        var inUse = IsActiveLocalModel(item);

        var iconGlyph = item.Kind switch
        {
            CapabilityKind.Model => "\uE8F1",
            CapabilityKind.Voice => "\uE720",
            CapabilityKind.Plugin => "\uE71D",
            CapabilityKind.Integration or CapabilityKind.McpServer => "\uE8A7",
            CapabilityKind.Agent => "\uE99A",
            CapabilityKind.CliTool => "\uE756",
            CapabilityKind.Utility => "\uE73A",
            CapabilityKind.Skill => "\uE82D",
            _ => "\uE946"
        };
        var kindColor = MarketplaceKindColor(item.Kind);
        var iconTile = new Border
        {
            Width = 42,
            Height = 42,
            CornerRadius = new CornerRadius(11),
            Margin = new Thickness(0, 2, 12, 0),
            VerticalAlignment = VerticalAlignment.Top,
            Background = new SolidColorBrush(Color.FromArgb(30, kindColor.Color.R, kindColor.Color.G, kindColor.Color.B)),
            Child = new TextBlock
            {
                Text = iconGlyph,
                FontFamily = App.IconFont,
                FontSize = 19,
                Foreground = kindColor,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            }
        };

        var name = new TextBlock { Text = item.Name, FontSize = 13.5, FontWeight = FontWeights.SemiBold, TextTrimming = TextTrimming.CharacterEllipsis };
        name.SetResourceReference(TextBlock.ForegroundProperty, "Fg");

        var infoStack = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        infoStack.Children.Add(name);

        if (!string.IsNullOrWhiteSpace(item.Description))
        {
            var desc = new TextBlock { Text = item.Description, FontSize = 12, TextWrapping = TextWrapping.Wrap, MaxHeight = 34, TextTrimming = TextTrimming.CharacterEllipsis, Margin = new Thickness(0, 2, 0, 0) };
            desc.SetResourceReference(TextBlock.ForegroundProperty, "Dim");
            infoStack.Children.Add(desc);
        }

        var metaText = offer is not null
            ? $"{offer.SizeMb:0} MB · ~{offer.MemoryGb:0.#} GB RAM · {offer.Cores}+ cores · {offer.Speed}"
            : BuildNonOfferMeta(item);
        var (status, statusColor) = MarketplaceStatus(item, offer, compatibility, inUse);
        var meta = new TextBlock { FontSize = 11, TextTrimming = TextTrimming.CharacterEllipsis, Margin = new Thickness(0, 4, 0, 0) };
        meta.SetResourceReference(TextBlock.ForegroundProperty, "Dim");
        var statusRun = new System.Windows.Documents.Run(status) { FontWeight = FontWeights.SemiBold };
        if (statusColor != null) statusRun.Foreground = Shell.B(statusColor);
        meta.Inlines.Add(statusRun);
        if (!string.IsNullOrWhiteSpace(metaText)) meta.Inlines.Add(new System.Windows.Documents.Run("    " + metaText));
        infoStack.Children.Add(meta);

        var actionButton = new Button
        {
            Content = offer != null && modelDownloads.ContainsKey(offer.File) ? "Progress"
                : item.Installed ? (isModel ? "Details" : "Manage")
                : item.Id.StartsWith("guide:", StringComparison.Ordinal) ? "Set up"
                : "View",
            MinWidth = 76,
            Padding = new Thickness(12, 6, 12, 6),
            Margin = new Thickness(12, 0, 0, 0),
            VerticalAlignment = VerticalAlignment.Center
        };
        actionButton.Click += (_, e) => { e.Handled = true; OpenMarketplaceOwner(item); };

        var row = new DockPanel { LastChildFill = true };
        DockPanel.SetDock(actionButton, Dock.Right);
        DockPanel.SetDock(iconTile, Dock.Left);
        row.Children.Add(actionButton);
        row.Children.Add(iconTile);
        row.Children.Add(infoStack);

        var card = new Border
        {
            Padding = new Thickness(10, 11, 10, 11),
            BorderThickness = new Thickness(0, 0, 0, 1),
            Background = Brushes.Transparent,
            Cursor = Cursors.Hand,
            Child = row
        };
        card.SetResourceReference(Border.BorderBrushProperty, "GlassStroke");
        card.MouseEnter += (_, _) => card.SetResourceReference(Border.BackgroundProperty, "InputBg");
        card.MouseLeave += (_, _) => card.Background = Brushes.Transparent;
        card.MouseLeftButtonUp += (_, _) => OpenMarketplaceOwner(item);
        return card;
    }

    static string BuildNonOfferMeta(CapabilityItem item)
    {
        var parts = new List<string>();
        if (!string.IsNullOrWhiteSpace(item.Publisher)) parts.Add(item.Publisher);
        parts.Add(item.Local ? "Local" : "Cloud");
        if (item.Capabilities is { Count: > 0 })
            parts.Add(string.Join(" · ", item.Capabilities.Take(3)));
        return string.Join(" · ", parts);
    }

    (string Text, string? Color) MarketplaceStatus(CapabilityItem item, IvoModel.Offer? offer, CompatibilityResult? compatibility, bool inUse)
    {
        if (inUse) return ("● In use", "#22C55E");
        if (offer != null && modelDownloads.ContainsKey(offer.File)) return ("Downloading", null);
        if (item.Id.StartsWith("model:", StringComparison.Ordinal)) return ("Configured", null);
        if (item.Installed) return (item.Enabled ? "Installed" : "Disabled", null);
        if (offer != null) return compatibility?.Compatible == true ? ("Fits this PC", "#22C55E") : ("Check requirements", "#F59E0B");
        return (item.Id.StartsWith("voice-pack:", StringComparison.Ordinal) ? "Downloadable" : "Needs setup", null);
    }

    FrameworkElement MarketplaceModelPreview(IvoModel.Offer offer, CompatibilityResult compatibility)
    {
        var file = System.IO.Path.Combine(IvoModel.Dir, offer.File);
        var have = System.IO.File.Exists(file);
        var inUse = have && IvoModel.Using && IvoModel.File.Equals(file, StringComparison.OrdinalIgnoreCase);
        var body = new StackPanel();

        var about = new TextBlock { Text = offer.About, FontSize = 12.5, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 4, 0, 12) };
        about.SetResourceReference(TextBlock.ForegroundProperty, "Dim");
        body.Children.Add(about);

        var specs = new UniformGrid { Columns = 2, Margin = new Thickness(0, 0, 0, 8) };
        foreach (var (label, value) in new[]
        {
            ("Download", $"{offer.SizeMb:0} MB"),
            ("Memory", $"~{offer.MemoryGb:0.#} GB RAM"),
            ("CPU", $"{offer.Cores}+ cores"),
            ("Speed", offer.Speed),
        })
        {
            var valueText = new TextBlock { Text = value, FontSize = 12, FontWeight = FontWeights.SemiBold, TextWrapping = TextWrapping.Wrap };
            valueText.SetResourceReference(TextBlock.ForegroundProperty, "Fg");
            var labelText = new TextBlock { Text = label, FontSize = 10.5, Margin = new Thickness(0, 0, 0, 2) };
            labelText.SetResourceReference(TextBlock.ForegroundProperty, "Dim");
            var cell = new Border
            {
                Padding = new Thickness(10, 8, 10, 8),
                Margin = new Thickness(0, 0, 6, 6),
                CornerRadius = new CornerRadius(9),
                BorderThickness = new Thickness(1),
                Child = new StackPanel { Children = { labelText, valueText } }
            };
            cell.SetResourceReference(Border.BackgroundProperty, "InputBg");
            cell.SetResourceReference(Border.BorderBrushProperty, "GlassStroke");
            specs.Children.Add(cell);
        }
        body.Children.Add(specs);

        var fit = new TextBlock
        {
            Text = compatibility.Compatible ? "Estimated to fit this PC" : "Not recommended for this PC",
            FontSize = 11.5, FontWeight = FontWeights.SemiBold, TextWrapping = TextWrapping.Wrap,
            Foreground = compatibility.Compatible ? Shell.B("#22C55E") : Shell.B("#F59E0B"),
            ToolTip = string.Join(Environment.NewLine, compatibility.Reasons)
        };
        body.Children.Add(fit);
        if (!compatibility.Compatible)
        {
            var reasons = new TextBlock { Text = string.Join(" · ", compatibility.Reasons), FontSize = 11, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 3, 0, 0) };
            reasons.SetResourceReference(TextBlock.ForegroundProperty, "Dim");
            body.Children.Add(reasons);
        }
        else if (IvoModel.Tight(offer))
        {
            var warning = new TextBlock
            {
                Text = $"Only {IvoModel.FreeGb():0.#} GB of RAM is free right now; close other apps before loading it.",
                FontSize = 11, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 3, 0, 0),
                Foreground = Shell.B("#F59E0B")
            };
            body.Children.Add(warning);
        }

        var sourcePage = ModelSourcePage(offer.Url);
        var sourceButton = new Button { Content = "View on Hugging Face", ToolTip = sourcePage.AbsoluteUri, Padding = new Thickness(12, 6, 12, 6), Margin = new Thickness(0, 10, 0, 0), HorizontalAlignment = HorizontalAlignment.Left };
        sourceButton.Click += (_, _) => OpenMarketplaceSource(sourcePage);
        body.Children.Add(sourceButton);

        var progress = new ProgressBar { Height = 4, Maximum = 100, Margin = new Thickness(0, 12, 0, 0), Visibility = Visibility.Collapsed };
        body.Children.Add(progress);

        modelDownloads.TryGetValue(offer.File, out var job);
        if (job != null) have = false; // a partly written file is not a usable model

        var actions = new WrapPanel { Margin = new Thickness(0, 10, 0, 0) };
        var action = new Button
        {
            Content = inUse ? "In use" : have ? "Use model" : $"Download ({offer.SizeMb:0} MB)",
            Padding = new Thickness(13, 6, 13, 6),
            IsEnabled = job == null && (have || compatibility.Compatible) && !inUse
        };
        if (!inUse) action.Style = (Style)FindResource("Shimmer");
        actions.Children.Add(action);
        body.Children.Add(actions);

        if (job != null)
        {
            var cancel = new Button { Content = "Cancel download", Padding = new Thickness(12, 6, 12, 6), Margin = new Thickness(8, 0, 0, 0) };
            cancel.Click += (_, _) => { job.Cts.Cancel(); cancel.IsEnabled = false; cancel.Content = "Cancelling…"; };
            actions.Children.Add(cancel);
            progress.Visibility = Visibility.Visible;
            job.Changed = () =>
            {
                progress.Value = job.Progress * 100;
                action.Content = $"Downloading… {job.Progress:P0}";
            };
            job.Changed();
        }

        action.Click += (_, _) =>
        {
            if (!have) { StartModelDownload(offer); return; }

            IvoModel.Unload();
            S.SmarterChatFile = IvoModel.Custom = file == IvoModel.Default ? "" : file;
            S.SmarterChat = IvoModel.On = true;
            SaveSettings();
            DrawAssistantCard();
            CloseModelPreview();
            DrawMarketplace();
        };

        if (have)
        {
            var remove = new Button { Content = "Remove", Padding = new Thickness(12, 6, 12, 6), Margin = new Thickness(8, 0, 0, 0) };
            remove.Click += async (_, _) =>
            {
                if (!await Confirm("Remove this model?", $"Delete {offer.Name} from this PC? Your chats and other models won't change.", "Remove", danger: true)) return;
                var selected = string.Equals(IvoModel.File, file, StringComparison.OrdinalIgnoreCase);
                if (selected) IvoModel.Unload();
                try { System.IO.File.Delete(file); }
                catch (Exception ex) { await Notice("Couldn't remove the model", ex.Message); DrawMarketplace(); return; }
                if (selected)
                {
                    var fallback = IvoModel.Catalog.Select(candidate => System.IO.Path.Combine(IvoModel.Dir, candidate.File))
                        .FirstOrDefault(path => !path.Equals(file, StringComparison.OrdinalIgnoreCase) && System.IO.File.Exists(path));
                    S.SmarterChatFile = IvoModel.Custom = fallback == null || fallback == IvoModel.Default ? "" : fallback;
                    if (fallback == null) S.SmarterChat = IvoModel.On = false;
                }
                SaveSettings();
                DrawAssistantCard();
                CloseModelPreview();
                DrawMarketplace();
            };
            actions.Children.Add(remove);
        }

        var preview = new Border
        {
            Margin = new Thickness(0, 0, 0, 10),
            Padding = new Thickness(14, 12, 14, 12),
            CornerRadius = new CornerRadius(12),
            BorderThickness = new Thickness(1),
            Child = body
        };
        preview.SetResourceReference(Border.BackgroundProperty, "InputBg");
        preview.SetResourceReference(Border.BorderBrushProperty, "GlassStroke");
        return preview;
    }

    async void StartModelDownload(IvoModel.Offer offer)
    {
        if (modelDownloads.ContainsKey(offer.File)) return;
        var job = modelDownloads[offer.File] = new ModelDownload();
        var flowId = OperationFlow.Begin("Model installation", $"Downloading {offer.Name}", "Preparing download…");
        Refresh();

        string? error = null;
        try
        {
            await IvoModel.Download(offer, new Progress<double>(p =>
            {
                if (!modelDownloads.ContainsKey(offer.File)) return; // late report after finishing
                job.Progress = p;
                job.Changed?.Invoke();
                OperationFlow.Update(flowId, $"Downloading {offer.Name} · {p:P0}", p);
            }), job.Cts.Token);
            OperationFlow.Finish(flowId, FlowState.Completed, $"{offer.Name} is downloaded and ready to use.");
        }
        catch (OperationCanceledException)
        {
            OperationFlow.Finish(flowId, FlowState.Cancelled, $"Download of {offer.Name} was cancelled.");
        }
        catch (Exception ex)
        {
            error = ex.Message;
            OperationFlow.Finish(flowId, FlowState.Failed, error);
        }
        finally
        {
            modelDownloads.Remove(offer.File);
            job.Cts.Dispose();
        }

        Refresh();
        if (error != null) _ = Notice("Couldn't download it", error);

        // Redraw the list, and the details window only if it still shows this model.
        void Refresh()
        {
            if (section != "marketplace") return;
            DrawMarketplace();
            if (modelPreviewFile == offer.File)
            {
                OpenModelPreview(offer.Name, MarketplaceModelPreview(offer, MarketplaceCompatibility(offer)));
                modelPreviewFile = offer.File;
            }
        }
    }

    static Uri ModelSourcePage(string modelUrl)
    {
        var builder = new UriBuilder(new Uri(modelUrl));
        builder.Query = "";
        builder.Fragment = "";
        var resolveAt = builder.Path.IndexOf("/resolve/", StringComparison.OrdinalIgnoreCase);
        if (resolveAt >= 0) builder.Path = builder.Path[..resolveAt];
        return builder.Uri;
    }

    void OpenMarketplaceSource(Uri source)
    {
        try
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(source.AbsoluteUri) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            _ = Notice("Couldn't open the model source", ex.Message);
        }
    }

    void OpenMarketplaceModelPreview(CapabilityItem item)
    {
        if (MarketplaceOffer(item) is { } offer)
        {
            var compatibility = MarketplaceCompatibility(offer);
            OpenModelPreview(offer.Name, MarketplaceModelPreview(offer, compatibility));
            modelPreviewFile = offer.File;
            return;
        }
        OpenModelPreview(item.Name, ConfiguredModelPreview(item));
    }

    Grid? modelPreviewLayer;

    void OpenModelPreview(string title, FrameworkElement content)
    {
        CloseModelPreview();
        if (SettingsPanel.Visibility != Visibility.Visible) OpenSettings("marketplace");

        var layer = modelPreviewLayer = new Grid();
        Panel.SetZIndex(layer, 1100);
        var backdrop = new Border();
        backdrop.SetResourceReference(Border.BackgroundProperty, "Backdrop");
        backdrop.MouseLeftButtonDown += (_, _) => CloseModelPreview();
        layer.Children.Add(backdrop);

        var header = PanelHead(title, "\uE8F1", "#5798C6", CloseModelPreview);
        DockPanel.SetDock(header, Dock.Top);
        var scroll = new ScrollViewer
        {
            Content = content,
            Padding = new Thickness(18, 4, 18, 18),
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled
        };
        var body = new DockPanel();
        body.Children.Add(header);
        body.Children.Add(scroll);
        var card = new Border
        {
            Width = 560, MaxHeight = 620, Margin = new Thickness(20),
            CornerRadius = new CornerRadius(16), BorderThickness = new Thickness(1),
            Child = body, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center
        };
        card.SetResourceReference(Border.BackgroundProperty, "PopupBg");
        card.SetResourceReference(Border.BorderBrushProperty, "GlassStroke");
        layer.Children.Add(card);
        layer.Focusable = true;
        layer.KeyDown += (_, e) => { if (e.Key == Key.Escape) { CloseModelPreview(); e.Handled = true; } };
        SettingsPanel.Children.Add(layer);
        layer.Focus();
    }

    void CloseModelPreview()
    {
        if (modelPreviewLayer == null) return;
        SettingsPanel.Children.Remove(modelPreviewLayer);
        modelPreviewLayer = null;
        modelPreviewFile = null;
    }

    FrameworkElement ConfiguredModelPreview(CapabilityItem item)
    {
        var modelId = item.Id.StartsWith("model:", StringComparison.Ordinal) ? item.Id["model:".Length..] : item.Name;
        var hero = new Border
        {
            Padding = new Thickness(14),
            CornerRadius = new CornerRadius(12),
            BorderThickness = new Thickness(1),
            Child = new Grid()
        };
        hero.SetResourceReference(Border.BackgroundProperty, "InputBg");
        hero.SetResourceReference(Border.BorderBrushProperty, "GlassStroke");
        var heroGrid = (Grid)hero.Child;
        heroGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        heroGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        heroGrid.Children.Add(new Border
        {
            Width = 42, Height = 42, CornerRadius = new CornerRadius(13), Margin = new Thickness(0, 0, 11, 0),
            Background = Shell.B("#255798C6"),
            Child = new TextBlock { Text = "\uE8F1", FontFamily = App.IconFont, FontSize = 19, Foreground = Shell.B("#5798C6"), HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center }
        });
        var heroText = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        var typeLabel = new TextBlock { Text = item.Local ? "LOCAL PROVIDER" : "CLOUD PROVIDER", FontSize = 9.5, FontWeight = FontWeights.SemiBold };
        typeLabel.SetResourceReference(TextBlock.ForegroundProperty, "Dim");
        var sourceTitle = new TextBlock { Text = item.Publisher, FontSize = 14, FontWeight = FontWeights.SemiBold };
        sourceTitle.SetResourceReference(TextBlock.ForegroundProperty, "Fg");
        heroText.Children.Add(typeLabel);
        heroText.Children.Add(sourceTitle);
        Grid.SetColumn(heroText, 1);
        heroGrid.Children.Add(heroText);

        var modelLabel = new TextBlock { Text = "Model ID", FontSize = 10.5 };
        modelLabel.SetResourceReference(TextBlock.ForegroundProperty, "Dim");
        var modelValue = new TextBlock { Text = modelId, FontSize = 12, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 2, 0, 0) };
        modelValue.SetResourceReference(TextBlock.ForegroundProperty, "Fg");
        var modelCard = new Border
        {
            Padding = new Thickness(12), CornerRadius = new CornerRadius(10), Margin = new Thickness(0, 10, 0, 0),
            Child = new StackPanel { Children = { modelLabel, modelValue } }
        };
        modelCard.SetResourceReference(Border.BackgroundProperty, "BoxCard");

        var sourceDescription = new TextBlock { Text = item.Description, FontSize = 11.5, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 10, 0, 0) };
        sourceDescription.SetResourceReference(TextBlock.ForegroundProperty, "Dim");

        var help = new TextBlock
        {
            Text = "Already configured in Ivo. Model IDs and capabilities are supplied by the provider; unsupported features are not inferred.",
            FontSize = 11.5, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 12, 0, 12)
        };
        help.SetResourceReference(TextBlock.ForegroundProperty, "Dim");

        var edit = new Button { Content = "Open provider settings", Padding = new Thickness(12, 6, 12, 6), HorizontalAlignment = HorizontalAlignment.Left };
        edit.Click += (_, _) => { CloseModelPreview(); OpenSettings("providers"); };
        return new StackPanel { Children = { hero, modelCard, sourceDescription, help, edit } };
    }

    void OpenMarketplaceOwner(CapabilityItem item)
    {
        if (item.Id.StartsWith("category:model-local", StringComparison.Ordinal))
        {
            marketplaceCategory = "AI Models";
            marketplaceInstalledView = false;
            marketplaceModelSource = "Local";
            DrawMarketplace();
            return;
        }
        if (item.Id.StartsWith("category:model-", StringComparison.Ordinal))
        {
            OpenSettings(item.Id == "category:model-embedding" ? "data" : "providers");
            return;
        }
        if (item.Kind == CapabilityKind.Model && (item.Id.StartsWith("model:", StringComparison.Ordinal) || MarketplaceOffer(item) is not null))
        {
            OpenMarketplaceModelPreview(item);
            return;
        }
        if (item.Id.StartsWith("voice-pack:", StringComparison.Ordinal) || item.Kind == CapabilityKind.Voice)
        {
            OpenSettings("voice");
            return;
        }
        switch (item.Kind)
        {
            case CapabilityKind.Skill: OpenSettings("skills"); break;
            case CapabilityKind.Plugin or CapabilityKind.McpServer: OpenSettings("tools"); break;
            case CapabilityKind.Agent: OpenSettings("subagents"); break;
            case CapabilityKind.CliTool: OpenSettings("agents"); break;
            case CapabilityKind.Integration: OpenSettings("connections"); break;
            case CapabilityKind.Utility: OpenSettings("tasks"); break;
            case CapabilityKind.Model: OpenSettings(item.Id == "category:model-embedding" ? "data" : "providers"); break;
            default: OpenSettings("marketplace"); break;
        }
    }

    void MarketplaceSearch_Changed(object sender, TextChangedEventArgs e)
    {
        marketplaceQuery = MarketplaceSearch.Text;
        var hasText = marketplaceQuery.Length > 0;
        if (MarketplaceSearchHint != null)
            MarketplaceSearchHint.Visibility = hasText ? Visibility.Collapsed : Visibility.Visible;
        if (MarketplaceSearchClear != null)
            MarketplaceSearchClear.Visibility = hasText ? Visibility.Visible : Visibility.Collapsed;
        if (section == "marketplace") DrawMarketplace();
    }

    void MarketplaceFilters_Click(object sender, RoutedEventArgs e)
    {
        marketplaceFiltersOpen = !marketplaceFiltersOpen;
        MarketplaceFiltersPanel.Visibility = marketplaceFiltersOpen ? Visibility.Visible : Visibility.Collapsed;
    }

    void MarketplaceFilter_Changed(object sender, RoutedEventArgs e)
    {
        if (section == "marketplace") DrawMarketplace();
    }
}
