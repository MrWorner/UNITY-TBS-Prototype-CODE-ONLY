using MG_HexGameTBS.GameManager;
using MG_HexGameTBS.Map;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MG_HexGameTBS.DebugTools
{
    public class MG_DebugGizmosCells : MonoBehaviour
    {
        [SerializeField] private Color _color = Color.cyan;
        [SerializeField] private Color _color2 = Color.red;

        private void Awake()
        {
            /*
            _cells.Clear();
            _cells2.Clear();
            */
        }

        void OnDrawGizmos()
        {
            /*
            if (_cells.Any())
            {
                foreach (var cell in _cells)
                {
                    Gizmos.color = _color;
                    Gizmos.DrawSphere(cell.WorldPos, 1.2f);
                }
            }

            if (_cells2.Any())
            {
                foreach (var cell in _cells2)
                {
                    Gizmos.color = _color2;
                    Gizmos.DrawSphere(cell.WorldPos, 0.5f);
                }
            }
            */
        }
    }
}