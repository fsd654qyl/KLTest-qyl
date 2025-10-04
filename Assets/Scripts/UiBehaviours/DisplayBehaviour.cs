using System.Linq;
using UnityEngine;

namespace UiBehaviours
{
    public class DisplayBehaviour : MonoBehaviour
    {
        [SerializeField] private GameObject[] initialDisplayGameObjects = { };
        private bool _dirty = false;

        private void Start()
        {
            DoInitializeDisplay();
        }

        private void OnEnable()
        {
            if (_dirty) DoInitializeDisplay();
        }

        private void OnDisable()
        {
            _dirty = true;
        }

        private void DoInitializeDisplay()
        {
            for (var i = 0; i < transform.childCount; i++)
            {
                var child = transform.GetChild(i);
                child.gameObject.SetActive(initialDisplayGameObjects.Contains(child.gameObject));
            }

            _dirty = false;
        }
    }
}