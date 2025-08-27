namespace FrameworkDesign.DotDotDot {
    public enum GameState {
        Start,
        Playing,
        GameOver
    }

    public class GameModel {

        public BindableProperty<int> killCount = new BindableProperty<int>() {
            Value = 0
        };

        public BindableProperty<int> Gold = new BindableProperty<int>() { 
            Value = 0
        };

        public BindableProperty<int> Score = new BindableProperty<int>() { 
            Value = 0
        };

        public BindableProperty<int> BestScore = new BindableProperty<int>() {
            Value = 0
        };
    }
}