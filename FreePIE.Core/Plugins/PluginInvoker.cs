using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Loader;
using FreePIE.Core.Common;
using FreePIE.Core.Contracts;
using FreePIE.Core.Model;
using FreePIE.Core.Persistence;
using FreePIE.Core.Persistence.Paths;

namespace FreePIE.Core.Plugins
{
    public class PluginInvoker : IPluginInvoker
    {
        private readonly ISettingsManager settingsManager;
        private readonly Func<Type, IPlugin> pluginFactory;
        private readonly IFileSystem fileSystem;
        private readonly IPaths paths;
        private const string pluginFolder = "plugins";
        private const string helpFolder = "help";

        private IEnumerable<Type> pluginTypes;
        private IEnumerable<Type> globalEnumTypes; 

        public PluginInvoker(ISettingsManager settingsManager, Func<Type, IPlugin> pluginFactory, IFileSystem fileSystem, IPaths paths)
        {
            this.settingsManager = settingsManager;
            this.pluginFactory = pluginFactory;
            this.fileSystem = fileSystem;
            this.paths = paths;
        }

        public IEnumerable<Type> ListAllPluginTypes()
        {
            if (pluginTypes != null)
                return pluginTypes;

            var path = paths.GetApplicationPath(pluginFolder);
            var dlls = fileSystem
                .GetFiles(path, "*.dll")
                .Where(dll => dll.EndsWith("dll", StringComparison.InvariantCultureIgnoreCase))
                .ToList();

            // Without a deps.json a resolver probes the whole folder and could pick the platform neutral stub of a package that other plugins need the Windows build of
            var resolvers = dlls
                .Where(dll => fileSystem.Exists(Path.ChangeExtension(dll, ".deps.json")))
                .Select(dll => new AssemblyDependencyResolver(dll))
                .ToList();
            var folders = new[] { path, paths.GetApplicationPath(string.Empty) };
            AssemblyLoadContext.Default.Resolving += (context, name) => ResolvePluginDependency(context, name, resolvers, folders);

            try
            {
                pluginTypes = dlls
                    .Select(LoadPluginAssembly)
                    .Where(a => a != null)
                    .SelectMany(a => a.GetTypes().Where(t => typeof(IPlugin).IsAssignableFrom(t) && t.IsClass && !t.IsAbstract)).ToList();

                return pluginTypes;
            }

            catch (ReflectionTypeLoadException e)
            {
                throw new Exception($"{e.Message}: {string.Join(";", e.LoaderExceptions.Select(le => le.Message).Distinct())}");
            }
        }

        // Plugins are loaded by name into the default context so they share FreePIE.Core.Contracts and the other app assemblies with FreePIE
        // Native DLLs and 32-bit assemblies, for example left in the folder by an older FreePIE, can't be loaded and hold no plugins
        private static Assembly LoadPluginAssembly(string dll)
        {
            try
            {
                return AssemblyLoadContext.Default.LoadFromAssemblyName(AssemblyName.GetAssemblyName(dll));
            }
            catch (BadImageFormatException)
            {
                return null;
            }
            catch (FileLoadException)
            {
                return null;
            }
        }

        // The deps.json of a plugin picks the Windows build of packages such as System.IO.Ports from its runtimes folder.
        // SDK wrappers that are not copied to the plugins folder are copied next to the exe
        private static Assembly ResolvePluginDependency(AssemblyLoadContext context, AssemblyName name, IEnumerable<AssemblyDependencyResolver> resolvers, IEnumerable<string> folders)
        {
            var path = resolvers
                .Select(resolver => resolver.ResolveAssemblyToPath(name))
                .Concat(folders.Select(folder => Path.Combine(folder, name.Name + ".dll")).Where(File.Exists))
                .FirstOrDefault(p => p != null);

            return path != null ? context.LoadFromAssemblyPath(path) : null;
        }

        public IEnumerable<IPlugin> InvokeAndConfigurePlugins(IEnumerable<Type> pluginTypes)
        {
            var plugins = pluginTypes.Select(t => pluginFactory(t)).ToList();
            plugins.ForEach(SetPluginProperties);
            return plugins;
        }

        public void PopulatePluginSettings()
        {
            var settings = settingsManager.Settings;

            var pluginTypes = ListAllPluginTypes();
            var removedPluginSettings = settings.PluginSettings.Where(ps => !pluginTypes.Any(pt => pt.FullName == ps.PluginType)).ToList();
            var addedPluginTypes = pluginTypes.Where(pt => !settings.PluginSettings.Any(ps => ps.PluginType == pt.FullName)).ToList();

            removedPluginSettings.ForEach(ps => settings.PluginSettings.Remove(ps));
            settings.PluginSettings.AddRange(addedPluginTypes.Select(ps => new PluginSetting(ps.FullName)));
            
            foreach(var pluginType in pluginTypes)
            {
                var plugin = pluginFactory(pluginType);
                var pluginSettings = settings.PluginSettings.First(ps => ps.PluginType == pluginType.FullName);

                pluginSettings.FriendlyName = plugin.FriendlyName;
                InitProperties(plugin, pluginSettings.PluginProperties);

                var helpFile = string.Format(@"{0}\{1}.rtf", paths.GetApplicationPath(helpFolder), pluginType.FullName);

                if(fileSystem.Exists(helpFile))
                {
                    pluginSettings.HelpFile = helpFile;
                }
            }
        }

        public IEnumerable<Type> ListAllGlobalEnumTypes()
        {
            if (globalEnumTypes != null)
                return globalEnumTypes;

            globalEnumTypes = AppDomain.CurrentDomain.GetAssemblies()
                .SelectMany(a => a.GetTypes())
                .Where(t => t.GetCustomAttributes(typeof(GlobalEnum), false).Any())
                .Distinct()
                .ToList();

            return globalEnumTypes;
        }

        private void InitProperties(IPlugin plugin, List<PluginProperty> properties)
        {
            int index = 0;
            bool moreProperties = false;
            do
            {
                if (index >= properties.Count)
                    properties.Add(new PluginProperty());

                moreProperties = plugin.GetProperty(index, properties[index]);
                if (moreProperties)
                {
                    var property = properties[index];
                    if (property.Value == null || (property.DefaultValue != null && property.Value.GetType() != property.DefaultValue.GetType()))
                        property.Value = property.DefaultValue;

                    index++;
                }
                else
                    properties.RemoveAt(index);
            }
            while (index < properties.Count || moreProperties);
        }

        private void SetPluginProperties(IPlugin plugin)
        {
            var pluginSettings = settingsManager.GetPluginSettings(plugin);
            var properties = pluginSettings.PluginProperties;

            plugin.SetProperties(properties.ToDictionary(p => p.Name, p => p.Value));
        }


    }
}
