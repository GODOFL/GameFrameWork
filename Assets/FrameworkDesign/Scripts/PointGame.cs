namespace FrameworkDesign.DotDotDot{
    public class PointGame : Architecture<PointGame>
    {
        protected override void Init()
        {
            Register(new GameModel());
        }
    }
}
