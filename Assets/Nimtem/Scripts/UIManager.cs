using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;

public sealed class UIManager : MonoBehaviour
{
    [SerializeField] private UpgradeVisual _upgradeVisualPrefab;
    [SerializeField] private RectTransform _upgradesRoot;
    [SerializeField] private RectTransform _shopRect;
    [SerializeField] private GameManager _gameManager;
    [SerializeField] private TMP_Text _moneyText;
    [SerializeField] private RectTransform _boarderRect;
    [SerializeField] private CustomToggle _toggle;
    private List<UpgradeVisual> allCreatedUpgrades = new();
    
    
    public void OpenShop()
    {
        _shopRect.DOKill();
        _shopRect.DOAnchorPosX(0, 1f).SetEase(Ease.OutCirc);
    }
    public void CloseShop(bool withAnim = false)
    {
        _toggle.SetState(false);
        _shopRect.DOKill();
        _shopRect.DOAnchorPosX(-_shopRect.sizeDelta.x, withAnim ? 1f : 0f).SetEase(Ease.OutCirc);
    }
    public void SetupAllUpgrades(List<UpgradeData> allUpgrades)
    {
        foreach(UpgradeVisual upVis in allCreatedUpgrades)
        {
            Destroy(upVis.gameObject);
        }
        allCreatedUpgrades.Clear();
        foreach(UpgradeData upgradeData in allUpgrades)
        {
            UpgradeVisual upgradeObj = GameObject.Instantiate(_upgradeVisualPrefab, _upgradesRoot);
            upgradeObj.Setup(_gameManager, upgradeData);
            allCreatedUpgrades.Add(upgradeObj);
        }
    }

    public void SetMoneyText(double value, double cps)
    {
        
        string text = MoneyFormat.GetFormat(value);
        if (cps != 0){
            text = $"{text} (+{MoneyFormat.GetFormat(cps)}/s)";
        }
        _moneyText.text = text;
    }
    public void Start()
    {
        CloseShop(false);
        Vector2 pos = _boarderRect.anchoredPosition;
        _boarderRect.anchoredPosition = new Vector2(0, _boarderRect.rect.height);
        _boarderRect.DOMoveY(pos.y, 1f).SetEase(Ease.OutCirc);
    }
}