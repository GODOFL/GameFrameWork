using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace FrameworkDesign.DotDotDot {
    public class GameStartPanel : MonoBehaviour {

        /// <summary>
        /// Enemy父节点
        /// </summary>
        public GameObject enemies;

        private void Start() {
            transform.Find("BtnStart").GetComponent<Button>().onClick.AddListener(() => { 
                gameObject.SetActive(false);

                //触发事件
                new StartGameCommand()
                    .Execute();
            });
        }
    }
}