using System;

// Event<T>是一个抽象类，要求T必须是 Event<T>的子类，并且具有无参数的构造函数
namespace FrameworkDesign {

    //事件泛型，基于委托
    public class Event<T> where T : Event<T> {

        private static Action mOnEvent;

        public static void Register(Action onEvent) {
            mOnEvent += onEvent;
        }

        public static void Unregister(Action onEvent) {
            mOnEvent -= onEvent;
        }

        public static void Trigger() {
            mOnEvent?.Invoke();
        }
    }
}