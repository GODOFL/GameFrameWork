using System;
using System.Collections.Generic;

namespace FrameworkDesign{
    //IOC控制反转（Inversion of Control, IoC）容器泛型
    public class IOCContainer
    {
        // 以Type为key，以对象为value
        Dictionary<Type, object> mInstances = new Dictionary<Type, object>();

        // 注册方法
        public void Register<T>(T instance){
            var key = typeof(T);

            if(mInstances.ContainsKey(key)){
                mInstances[key] = instance;
            }
            else{
                mInstances.Add(key, instance);
            }
        }

        // 获取方法
        public T Get<T>() where T : class{
            var key = typeof(T);

            if(mInstances.TryGetValue(key, out var retInstance)){
                return retInstance as T;
            }

            return null;
        }
    }
}