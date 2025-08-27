using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FrameworkDesign.IOCExample{
    public class IOCExample : MonoBehaviour
    {
        private void Start() {
            var container = new IOCContainer();

            container.Register(new BluetoothManager());

            var BluetoothManager = container.Get<BluetoothManager>();

            BluetoothManager.Connect();
        }

        public class BluetoothManager{
            public void Connect(){
                Debug.Log("蓝牙链接成功");
            }
        }
    }
}