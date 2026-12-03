using System.Windows;
using System.Windows.Controls;

namespace FreePIE.GUI.Common.AvalonDock
{
    public class AutobinderTemplateSelector : DataTemplateSelector
    {
        public DataTemplate Template { get; set; }

        // AvalonDock also hands the selector the view it created for a model, that view is shown as it is
        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            return item is UIElement ? null : Template;
        }
    }

    public class AutobinderTemplate : DataTemplate
    {
        
    }
}
