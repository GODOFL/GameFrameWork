using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FrameworkDesign.DotDotDot {
    public class Game : MonoBehaviour {
        private void OnEnable() {
            GameStartEvent.Register(OnGameStart);

            // 这个监听是为了判断游戏是否结束，代码迁移到了KillEnemyCommand中，这个监听就不需要了
            // GameModel.killCount.OnValueChanged += OnEnemyKilled;
        }

        private void OnDisable() {
            GameStartEvent.Unregister(OnGameStart);
            // GameModel.killCount.OnValueChanged -= OnEnemyKilled;
        }

        private void Awake() {
            
        }

        private void OnGameStart() {
            transform.Find("Enemies").gameObject.SetActive(true);
        }

        // 将通关判断逻辑迁移到了Command中执行
        // private void OnEnemyKilled(int killCount) {

        //     if (killCount == 9) {
        //         new PassGameCommand()
        //             .Execute();
        //     }
        // }
    }
}