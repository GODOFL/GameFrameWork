namespace FrameworkDesign.DotDotDot{
    public struct StartGameCommand : ICommand
    {
        public void Execute()
        {
            GameStartEvent.Trigger();
        }
    }
}