using UnityEngine;

namespace Zijian
{
    public enum FarmBuildKind { CowBarnPad, ChickenCoopPad, SheepShelterPad, CowBarn, ChickenCoop, SheepShelter, FeedTrough, WaterTrough }

    public sealed class FarmBuildPiece : MonoBehaviour
    {
        [SerializeField] FarmBuildKind kind;
        public FarmBuildKind Kind => kind;
        public bool IsFoundation => (int)kind < 3;
        public int RequiredFoundation => kind switch
        {
            FarmBuildKind.CowBarn => (int)FarmBuildKind.CowBarnPad,
            FarmBuildKind.ChickenCoop => (int)FarmBuildKind.ChickenCoopPad,
            FarmBuildKind.SheepShelter => (int)FarmBuildKind.SheepShelterPad,
            _ => -1
        };
        public Vector2Int Cell { get; private set; }
        public void SetCell(Vector2Int cell) { Cell = cell; }
        public static string DisplayName(FarmBuildKind kind) => kind switch
        {
            FarmBuildKind.CowBarnPad => "Cow Barn Pad",
            FarmBuildKind.ChickenCoopPad => "Chicken Coop Pad",
            FarmBuildKind.SheepShelterPad => "Sheep Shelter Pad",
            FarmBuildKind.CowBarn => "Cow Barn",
            FarmBuildKind.ChickenCoop => "Chicken Coop",
            FarmBuildKind.SheepShelter => "Sheep Shelter",
            FarmBuildKind.FeedTrough => "Feed Trough",
            _ => "Water Trough"
        };
    }
}
