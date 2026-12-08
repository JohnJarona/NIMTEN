using UnityEngine;

[CreateAssetMenu(fileName = "Upgrade Data", menuName = "ClickerGame/")]
public sealed class UpgradeData : ScriptableObject
{
    public Sprite IconSpr;
    public UpgradeType upgradeType;
    public string NameOfUpgrade = "None";
    public double UpgradeCost = 10;
    public double DataPower = 1;
}
public enum UpgradeType
{
    cps,
    clickPower
}