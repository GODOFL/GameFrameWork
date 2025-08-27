using FrameworkDesign;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.UI;


namespace CounterApp {
    public class CounterViewController : MonoBehaviour {

        private CounterModel mCounterModel;

        private void Start() {

            mCounterModel = CounterApp.Get<CounterModel>();

            mCounterModel.Count.OnValueChanged += OnCountChanged;

            OnCountChanged(mCounterModel.Count.Value);

            transform.Find("BtnAdd").GetComponent<Button>().onClick.AddListener(() => { 
                // ½»»¥Âß¼­
                new AddCountCommand()
                    .Execute();
            });

            transform.Find("BtnSub").GetComponent<Button>().onClick.AddListener(() => {
                // ½»»¥Âß¼­
                new SubCountCommand()
                    .Execute();
            });
        }

        private void OnDestroy() {
            mCounterModel.Count.OnValueChanged -= OnCountChanged;
            mCounterModel = null;
        }

        private void OnCountChanged(int newCount) {
            transform.Find("CountText").GetComponent<Text>().text = newCount.ToString();
        }
    }

    public class CounterModel {

        public BindableProperty<int> Count = new BindableProperty<int>() {
            Value = 0
        };
    }
}