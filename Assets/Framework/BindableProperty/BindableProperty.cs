using System;

namespace FrameworkDesign {
    public class BindableProperty<T> where T : IEquatable<T> {

        // 可绑定属性泛型
        // 储存真正的值
        private T mValue = default(T);

        public Action<T> OnValueChanged;

        // get返回真正的值，set顺便调用值改变事件
        public T Value { 
            get => mValue;

            set {
                if (!value.Equals(mValue)) { 
                    mValue = value;

                    OnValueChanged?.Invoke(value);
                }
            }
        }
    }
}