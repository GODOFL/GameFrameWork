using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace FrameworkDesign.DotDotDot { 
    public class Enemy : MonoBehaviour {
        private void OnMouseDown() {
            Destroy(gameObject);

            new KillEnemyCommand()
                .Execute();
        }
    }
}

