using System.Collections;
using System.Collections.Generic;
using FrameworkDesign;
using FrameworkDesign.DotDotDot;
using UnityEditor.Build.Content;
using UnityEngine;

namespace CounterApp {
    public struct SubCountCommand : ICommand {
        public void Execute() {
            CounterApp.Get<CounterModel>().Count.Value--;
        }
    }
}