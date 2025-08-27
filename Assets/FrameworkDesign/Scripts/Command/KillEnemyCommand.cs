namespace FrameworkDesign.DotDotDot{
    public struct KillEnemyCommand : ICommand
    {
        public void Execute()
        {
            var gmaeModel = PointGame.Get<GameModel>();

            gmaeModel.killCount.Value++;

            if(gmaeModel.killCount.Value == 9){
                GamePassEvent.Trigger();
            }
        }
    }
}