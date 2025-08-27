using System;
using System.Reflection;

// Singleton<T>是一个抽象类，要求T必须是 Singleton<T>的子类，并且具有无参数的构造函数
namespace FrameworkDesign{

    // 单例泛型
    public class Singleton<T> where T : Singleton<T>
    {
        private static T mInstance;

        public static T Instance{
            get{
                if(mInstance == null){

                    // 涉及知识反射
                    // 这段代码的目的是找到指定类型中非公共实例构造函数中参数个数为0的构造函数
                    // GetConstructors中无参数时返回为当前 Type 定义的所有公共构造函数，在这里是获取非公共实例构造函数（即私有构造函数）
                    // 然后判断找到构造函数的参数个数是否为0
                    var type = typeof(T);
                    var ctors = type.GetConstructors(BindingFlags.Instance | BindingFlags.NonPublic);
                    var ctor = Array.Find(ctors, c => c.GetParameters().Length == 0);

                    if(ctor == null){
                        throw new Exception("Non Public Constructor Not Fount in" + type.Name);
                    }

                    // ctor.Invoke(null) 使用反射调用构造函数，可以绕过构造函数的可见性限制，实例化一个object对象。然后，使用 as T 进行类型转换，确保对象符合类型 T，并将其赋值给 mInstance。
                    mInstance = ctor.Invoke(null) as T;
                }

                return mInstance;
            }
        }
    }
}