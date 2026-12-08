using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    //Unity
    [SerializeField] private UpgradeVisual _upgradeVisualPrefab;
    [SerializeField] private RectTransform _upgradesRoot;
    [SerializeField] private RectTransform _shopRect;
    [SerializeField] private TMP_Text _moneyText;
    [SerializeField] private RectTransform _boarderRect;
    [SerializeField] private CustomToggle _toggle;
    private List<UpgradeVisual> allCreatedUpgrades = new();
    //Game
    [SerializeField] private List<UpgradeStruct> _allUpgades;
    [SerializeField] private RectTransform _clickerVisual;
    [SerializeField] private Image _clickerImageBlink;
    [SerializeField] private ClickParticle _clickParticlePrefab;
    [SerializeField] private RectTransform _clickParticleRoot;
    //combo
    [SerializeField] private Slider _comboSlider;
    [SerializeField] private TMP_Text _comboText;
    [SerializeField] private RectTransform _comboTextRect;
    [SerializeField] private Image _comboImg;
    [SerializeField] private Color _comboStartCol;
    [SerializeField] private Color _comboEndCol;
    [SerializeField] private int _comboMaxValue;
    //prestige
    [SerializeField] private GameObject _prestigeButtonObj;
    [SerializeField] private TMP_Text _prestigeCostText;
    [SerializeField] private TMP_Text _prestigeTimesText;
    [SerializeField] private TMP_Text _prestigeMultText;
    [SerializeField] private GameObject _prestigeObj;
    [SerializeField] private CanvasGroup _prestigeFlashCanG;
    [SerializeField] private TMP_Text _prestigeFlashSymbolText;
    //Stats
    [SerializeField] private TMP_Text _statsTotalTimeText;
    [SerializeField] private TMP_Text _statsUpgradesTotalText;
    [SerializeField] private TMP_Text _statsTotalMoneyText;
    //End
    [SerializeField] private GameObject _endgameObj;
    [SerializeField] private TMP_Text _endgameCostText;
    //audio
    [SerializeField] private AudioSource _clickSource;
    [SerializeField] private AudioSource _prestigeSource;
    public double Money { get; private set; }
    public double ClickPower { get; private set; }
    public double CPS { get; private set; }
    private const float _glInterval = 33f/1000f;
    private float _comboVal;
    private float _comboDownVal;
    private float _prestigeMult = 1f;
    private float _prestigeTimes;
    private double _prestigeCost = 500000;
    private double _moneyTotal;
    private double _upgradesTotal;
    private double _timePlayed;
    private double _endGameCost = 1e24;
    public void BuyUpgrade()
    {
        _upgradesTotal++;
        _statsUpgradesTotalText.text = $"Upgrades purchased: {_upgradesTotal}";
    }
    public void TryEndGame()
    {
        if (Money > _endGameCost)
        {
            SceneManager.LoadScene(2);
        }
    }
    public void UpdatePrestige()
    {
        if (_prestigeTimes == 10) _prestigeButtonObj.SetActive(false);
        CloseShop(false);
        _prestigeObj.SetActive(_prestigeTimes != 0);
        if (_prestigeTimes > 2)
        {
            _endgameObj.SetActive(true);
            UpdateEndCostText();
        }
        _prestigeMultText.text = $"{_prestigeMult:F2}x";
        UpdatePrestigeCostText();
        string pSymbol = _prestigeTimes switch
        {
            1 => "I",
            2 => "II",
            3 => "III",
            4 => "IV",
            5 => "V",
            6 => "VI",
            7 => "VII",
            8 => "VIII",
            9 => "IX",
            10 => "X",
            _ => _prestigeTimes.ToString()
        };
        List<UpgradeData> upgradesWithP = new();
        for(int i = 0; i < _prestigeTimes+1; i++)
        {
            if (i > _allUpgades.Count-1) break;
            upgradesWithP.AddRange(_allUpgades[i].upgrades);
        }
        upgradesWithP = upgradesWithP.OrderByDescending(up => up.upgradeType).ThenBy(up => up.DataPower).ToList();
        SetupAllUpgrades(upgradesWithP);
        _prestigeTimesText.text = "Prestige: " + pSymbol;
        _prestigeFlashSymbolText.text = pSymbol;
        _comboVal = 0;
        UpdateComboMetr();
    }
    public void TryDoPrestige()
    {
        if (Money > _prestigeCost)
        {
            _prestigeMult *= 2;
            _prestigeTimes++;
            _prestigeCost *= 15;
            SetClickPower(1);
            SetCPS(0);
            SetMoney(0);

            UpdatePrestige();
            _prestigeSource.Play();
            _prestigeFlashCanG.alpha = 1;
            _prestigeFlashCanG.DOFade(0, 10f);
        }

    }
    public void SetMoney(double val)
    {
        Money = val;
        SetMoneyText(val, CPS);
    }
    public void SetClickPower(double val)
    {
        ClickPower = val;
    }
    public void SetCPS(double val)
    {
        CPS = val;
        SetMoneyText(Money, val * _prestigeMult);
    }
    public void Click()
    {
        _clickSource.Play();
        _comboDownVal = 0;
        
        UpdateComboMetr();
        float comboBonus = 1 + (_comboVal * 4f / _comboMaxValue);
        _comboVal += 1f;
        double addMoney = ClickPower * comboBonus * _prestigeMult;
        
        SetMoney(Money + addMoney);
        _moneyTotal += addMoney;
        _clickerVisual.DOKill();
        _clickerImageBlink.DOKill();
        _clickerVisual.eulerAngles = Vector3.zero;
        _clickerVisual.localScale = Vector3.one * 1.5f;
        _clickerImageBlink.color = Color.white;
        _clickerVisual.DOShakeRotation(1, 5, 25, 200).SetEase(Ease.OutCirc);
        _clickerVisual.DOScale(Vector3.one, 1f).SetEase(Ease.OutCirc);
        _clickerImageBlink.DOFade(0,0.5f).SetEase(Ease.OutCirc);


        _comboTextRect.DOKill();
        _comboTextRect.eulerAngles = Vector3.zero;
        _comboTextRect.localScale = Vector3.one * 1.5f;
        _comboTextRect.DOShakeRotation(1, 5, 25, 200).SetEase(Ease.OutCirc);
        _comboTextRect.DOScale(Vector3.one, 1f).SetEase(Ease.OutCirc);
        ClickParticle particle = GameObject.Instantiate(_clickParticlePrefab, _clickParticleRoot);
        
        Vector3 pos = Camera.main.ScreenToWorldPoint(Utils.MousePosition());
        pos.z = 0;
        particle.transform.position = pos;
        particle.SetValue(addMoney);
    }
    public void Start()
    {
        _endgameObj.SetActive(false);
        UpdatePrestige();
        StartCoroutine(CoGameloop());
        SetupAllUpgrades(_allUpgades[0].upgrades);
        SetMoney(0);
        SetCPS(0);
        SetClickPower(1);
        _comboSlider.maxValue = _comboMaxValue;
        UpdateComboMetr();
        _statsTotalMoneyText.text = $"Total money: {MoneyFormat.GetFormat(_moneyTotal)}";
        _statsTotalTimeText.text = "Time played: 00:00";
        _statsUpgradesTotalText.text = $"Upgrades purchased: 0";


        CloseShop(false);
        Vector2 pos = _boarderRect.anchoredPosition;
        _boarderRect.anchoredPosition = new Vector2(0, _boarderRect.rect.height);
        _boarderRect.DOMoveY(pos.y, 1f).SetEase(Ease.OutCirc);
    }
    public void Update()
    {
        if (_comboVal > 0)
        {
            _comboVal += - _comboDownVal * Time.deltaTime;
            UpdateComboMetr();
        }
        _timePlayed += Time.deltaTime;
        _statsTotalTimeText.text = $"Time played: {Math.Floor(_timePlayed / 60f) % 60:00}:{Math.Floor(_timePlayed) % 60:00}";
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            Click();
        }
    }
    public void LateUpdate()
    {
        _comboDownVal += 0.005f;
    }
    public void UpdateComboMetr()
    {
        _comboVal = Math.Clamp(_comboVal, 0, _comboMaxValue);
        Color col = Color.Lerp(_comboStartCol, _comboEndCol, _comboVal / _comboMaxValue);
        _comboImg.color = col;
        _comboSlider.value = _comboVal;
        _comboText.text = $"{1 + (_comboVal * 4f / _comboMaxValue):F2}x";
        _comboText.color = col;
    }
    public IEnumerator CoGameloop()
    {
        while(true)
        {
            SetMoney(Money + CPS * _glInterval * _prestigeMult);
            _moneyTotal += CPS * _glInterval * _prestigeMult;
            _statsTotalMoneyText.text = $"Total money: {MoneyFormat.GetFormat(_moneyTotal)}";
            yield return new WaitForSeconds(_glInterval);
        }
    }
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
            upgradeObj.Setup(this, upgradeData);
            allCreatedUpgrades.Add(upgradeObj);
        }
    }
    public void UpdatePrestigeCostText()
    {
        string str = $"{MoneyFormat.GetFormat(_prestigeCost)} ({Math.Min(Money/_prestigeCost*100, 100):F2}%)";
        _prestigeCostText.text = str;
    }
    public void UpdateEndCostText()
    {
        string str = $"{MoneyFormat.GetFormat(_endGameCost)} ({Math.Min(Money/_endGameCost*100, 100):F3}%)";
        _endgameCostText.text = str;
    }
    public void SetMoneyText(double value, double cps)
    {
        
        string text = MoneyFormat.GetFormat(value);
        if (cps != 0){
            text = $"{text} (+{MoneyFormat.GetFormat(cps)}/s)";
        }
        UpdatePrestigeCostText();
        UpdateEndCostText();
        _moneyText.text = text;
    }
}