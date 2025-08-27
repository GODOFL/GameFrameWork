// Architecture<T>是一个抽象类，要求T必须是 Architecture<T>的子类，并且具有无参数的构造函数
// 想办法把Init交给子类实现，留给子类提供必备的注册方法Register
// 此类增加了模块访问限制，规避了Singleton所带来的风险
// 在统一的地方去注册模块，省去了维护一个“架构草图”的麻烦
// 更符合SOLID(单一职责原则(SRP)，开闭原则(OCP)，里氏替换原则(LSP)，接口隔离原则(ISP)，依赖倒置原则(DIP))原则
namespace FrameworkDesign{
    /// <summary>
    /// 架构
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public abstract class Architecture<T> where T : Architecture<T>, new()
    {
        #region 类似单例模式，但是仅在内部访问
        private static T mArchitecture;

        //确保Container是有实例的
        static void MakeSureArchitecture(){
            if(mArchitecture == null){
                mArchitecture = new T();
                mArchitecture.Init();
            }
        }
        #endregion

        private IOCContainer mContainer = new IOCContainer();

        // 留给子类注册模块
        protected abstract void Init();

        // 提供一个注册模块的API
        public static T Get<T>() where T : class{
            MakeSureArchitecture();

            return mArchitecture.mContainer.Get<T>();
        }

        // 提供一个获取模块的API
        public void Register<T>(T instance){
            MakeSureArchitecture();

            mArchitecture.mContainer.Register<T>(instance);
        }
    }
}