using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FrameworkDesign.DotDotDot {
    public class UI : MonoBehaviour {
        private void OnEnable() {
            GamePassEvent.Register(OnGamePass);
        }

        private void OnDisable() {
            GamePassEvent.Unregister(OnGamePass);
        }

        private void OnGamePass() {
            transform.Find("Canvas/GamePassPanel").gameObject.SetActive(true);
        }
    }
}

