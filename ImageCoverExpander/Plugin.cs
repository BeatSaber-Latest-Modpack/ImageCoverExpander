using IPA;
using IPALogger = IPA.Logging.Logger;
using SiraUtil.Zenject;

namespace ImageCoverExpander
{
    [Plugin(RuntimeOptions.SingleStartInit)]
    public class Plugin
    {
        internal static Plugin Instance { get; private set; }
        internal static IPALogger Log { get; private set; }

        [Init]
        public Plugin(Zenjector zenjector, IPALogger logger)
        {
            Instance = this;
            Log = logger;
            zenjector.UseLogger(logger);
            zenjector.Install<MenuInstaller>(Location.Menu);
            Log.Info("ImageCoverExpander initialized.");
        }
    }
}
