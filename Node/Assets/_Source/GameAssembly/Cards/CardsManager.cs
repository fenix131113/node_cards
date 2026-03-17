using GameAssembly.Cards.Data;
using GameAssembly.Graphs;
using GameAssembly.StatsSystem;
using UnityEngine;

namespace GameAssembly.Cards
{
    public class CardsManager : MonoBehaviour
    {
        [SerializeField] private CardsGraph cardsGraph;

        private Stats _stats;

        public void Construct(Stats stats) => _stats = stats;

        private void Awake()
        {
            cardsGraph.Reset();
        }
        
        public CardsDataSO GetCurrentCardData() =>  cardsGraph.GetCurrentCardData();
        public bool IsEnded() =>  cardsGraph.IsEnded();

        public void AcceptCard()
        {
            cardsGraph.MoveNext(true);
            ApplyCurrentStats();
        }

        public void RejectCard()
        {
            cardsGraph.MoveNext(false);
            ApplyCurrentStats();
        }

        public void GoPreviousCard()
        {
            RevertCurrentStats();
            cardsGraph.MoveBack();
        }

        private void ApplyCurrentStats()
        {
            foreach (var unit in cardsGraph.GetCurrentCardData().StatsChanges)
                _stats.ChangeValue(unit.statType, unit.value);
        }

        private void RevertCurrentStats()
        {
            foreach (var unit in cardsGraph.GetCurrentCardData().StatsChanges)
                _stats.ChangeValue(unit.statType, -unit.value);
        }
    }
}