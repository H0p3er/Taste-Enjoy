using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class MotivationBar : MonoBehaviour
{
    [SerializeField] Slider slider;

    [SerializeField] float _decreaseValue;

    [SerializeField] float _tick = 1f;

    [SerializeField] FlavorRatingSO _scoreSO;

    [SerializeField] GameOverScreen _gameOverScreen;

    [SerializeField] GameCompleteScreen _gameCompleteScreen;

    private void Awake()
    {
        slider = gameObject.GetOrAddComponent<Slider>();
        slider.value = 0.7f;
    }

    private void OnEnable()
    {
        _scoreSO.Score += OnEat;
    }

    private void OnDisable()
    {
        _scoreSO.Score -= OnEat;
    }

    private void OnEat(FlavorRating rating)
    {
        float currentSliderValue = slider.value;

        slider.value = currentSliderValue + FlavorRatingToFloat(rating);
    }


    void Start()
    {
        StartCoroutine(DecreaseValuePerTick());
    }

    public float FlavorRatingToFloat(FlavorRating flavorRating)
    {
        float result = 0f;
        switch (flavorRating)
        {
            case FlavorRating.Terrible:
                result = -0.5f;
                break;
            case FlavorRating.Bad:
                result = -0.25f;
                break;
            case FlavorRating.Good:
                result = 0.1f;
                break;
            case FlavorRating.Yummy:
                result = 0.35f;
                break;
            case FlavorRating.Perfect:
                result = 0.9f;
                break;
        }
        return result;
    }

    IEnumerator DecreaseValuePerTick()
    {
        while (slider.value > 0)
        {

            if (slider.value >= 0.9f)
            {
               /* Debug.Log("Win");*/
                _gameCompleteScreen.OnActive();
                yield break;
            }

            slider.value -= _decreaseValue;
            yield return new WaitForSeconds(_tick);
        }

        slider.value = 0f;

        _gameOverScreen.OnActive();

    }
}
