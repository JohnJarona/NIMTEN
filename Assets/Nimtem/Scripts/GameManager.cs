using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [SerializeField] private UpgradeData[] _allUpgades;
    [SerializeField] private UIManager _uiManager;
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
    [SerializeField] private TMP_Text _prestigeCostText;
    [SerializeField] private TMP_Text _prestigeTimesText;
    [SerializeField] private TMP_Text _prestigeMultText;
    [SerializeField] private GameObject _prestigeObj;
    [SerializeField] private CanvasGroup _prestigeFlashCanG;
    [SerializeField] private TMP_Text _prestigeFlashSymbolText;
    public double Money { get; private set; }
    public double ClickPower { get; private set; }
    public double CPS { get; private set; }
    private const float _glInterval = 33f/1000f;
    private float _comboVal;
    private float _comboDownVal;
    private float _prestigeMult = 1f;
    private float _prestigeTimes;
    private double _prestigeCost = 1000000;
    public void UpdatePrestige()
    {
        _uiManager.CloseShop(false);
        _prestigeObj.SetActive(_prestigeTimes != 0);
        _prestigeMultText.text = $"{_prestigeMult:F2}x";
        _prestigeCostText.text = MoneyFormat.GetFormat(_prestigeCost);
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
        _prestigeTimesText.text = "Prestige: " + pSymbol;
        _prestigeFlashSymbolText.text = pSymbol;
    }
    public void TryDoPrestige()
    {
        if (Money > _prestigeCost)
        {
            _prestigeMult *= 2;
            _prestigeTimes++;
            _prestigeCost *= 10;
            SetClickPower(1);
            SetCPS(0);
            SetMoney(0);

            UpdatePrestige();
            _prestigeFlashCanG.alpha = 1;
            _prestigeFlashCanG.DOFade(0, 10f);
        }

    }
    public void SetMoney(double val)
    {
        Money = val;
        _uiManager.SetMoneyText(val, CPS);
    }
    public void SetClickPower(double val)
    {
        ClickPower = val;
    }
    public void SetCPS(double val)
    {
        CPS = val;
        _uiManager.SetMoneyText(Money, val);
    }
    public void Click()
    {
        _comboDownVal = 0;
        
        UpdateComboMetr();
        float comboBonus = 1 + (_comboVal * 1.5f / _comboMaxValue);
        _comboVal += 1f;
        double addMoney = ClickPower * comboBonus * _prestigeMult;
        
        SetMoney(Money + addMoney);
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
        
        Vector3 pos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        pos.z = 0;
        particle.transform.position = pos;
        particle.SetValue(addMoney);
    }
    public void Start()
    {
        UpdatePrestige();
        StartCoroutine(CoGameloop());
        _uiManager.SetupAllUpgrades(_allUpgades);
        SetMoney(0);
        SetCPS(0);
        SetClickPower(1);
        _comboSlider.maxValue = _comboMaxValue;
        UpdateComboMetr();
    }
    public void Update()
    {
        if (_comboVal > 0)
        {
            _comboVal += - _comboDownVal * Time.deltaTime;
            UpdateComboMetr();
        }
    }
    public void LateUpdate()
    {
        _comboDownVal += 0.025f;
    }
    public void UpdateComboMetr()
    {
        _comboVal = Math.Clamp(_comboVal, 0, _comboMaxValue);
        Color col = Color.Lerp(_comboStartCol, _comboEndCol, _comboVal / _comboMaxValue);
        _comboImg.color = col;
        _comboSlider.value = _comboVal;
        _comboText.text = $"{1 + (_comboVal * 1.5f / _comboMaxValue):F2}x";
        _comboText.color = col;
    }
    public IEnumerator CoGameloop()
    {
        while(true)
        {
            SetMoney(Money + CPS * _glInterval);
            yield return new WaitForSeconds(_glInterval);
        }
    }
}