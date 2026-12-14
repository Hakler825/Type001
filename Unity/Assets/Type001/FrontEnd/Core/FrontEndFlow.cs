namespace SinMage.Type001.FrontEnd
{
    public enum FrontEndScreen { Studio, LegalPlaceholder, IntroPlaceholder, Title, MainMenu, Options }

    /// <summary>No career or creation routing exists in this first increment.</summary>
    public sealed class FrontEndFlow
    {
        public FrontEndScreen Screen { get; private set; } = FrontEndScreen.Studio;

        public bool IsTimedScreen => Screen == FrontEndScreen.Studio ||
            Screen == FrontEndScreen.LegalPlaceholder || Screen == FrontEndScreen.IntroPlaceholder;

        public bool Advance()
        {
            switch (Screen)
            {
                case FrontEndScreen.Studio: Screen = FrontEndScreen.LegalPlaceholder; break;
                case FrontEndScreen.LegalPlaceholder: Screen = FrontEndScreen.IntroPlaceholder; break;
                case FrontEndScreen.IntroPlaceholder: Screen = FrontEndScreen.Title; break;
                case FrontEndScreen.Title: Screen = FrontEndScreen.MainMenu; break;
                default: return false;
            }
            return true;
        }

        public bool OpenOptions()
        {
            if (Screen != FrontEndScreen.MainMenu) return false;
            Screen = FrontEndScreen.Options;
            return true;
        }

        public bool Back()
        {
            if (Screen != FrontEndScreen.Options) return false;
            Screen = FrontEndScreen.MainMenu;
            return true;
        }
    }
}
