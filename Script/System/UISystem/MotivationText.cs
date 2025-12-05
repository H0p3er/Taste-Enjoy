using DG.Tweening;
using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class MotivationText : MonoBehaviour {
    [SerializeField] TMP_Text _text;
    [SerializeField] Color _terribleColor;
    [SerializeField] Color _goodColor;
    [SerializeField] Color _perfectColor;

    [SerializeField] float _appearDuration;

    [SerializeField] FlavorRatingSO _flavorRatingSO;

    private void Awake()
    {
        _text = GetComponent<TMP_Text>();

        _text.DOFade(0f, 0f);
    }

    private void OnEnable()
    {
        if (_flavorRatingSO != null) _flavorRatingSO.Score += OnRating;
    }

    private void OnDisable()
    {
        if (_flavorRatingSO != null) _flavorRatingSO.Score -= OnRating;
    }

    private void OnRating(FlavorRating rating)
    {
        switch (rating)
        {
            case FlavorRating.Terrible:
                _text.text = "Terrible!!";
                _text.color = _terribleColor;
                break;
            case FlavorRating.Bad:
                _text.text = "Badd!!";
                break;
            case FlavorRating.Good:
                _text.text = "Good!!";
                _text.color = _goodColor;
                break;
            case FlavorRating.Yummy:
                _text.text = "Yummy!!";
                break;
            case FlavorRating.Perfect:
                _text.text = "Perfect!!";
                _text.color = _perfectColor;
                break;
        }


        Sequence sequence = DOTween.Sequence();

        sequence.Append(_text.DOFade(1f, _appearDuration)).
            AppendInterval(1f).
            Append(_text.DOFade(0f, _appearDuration));

        DOTween.Kill(sequence);

    }




    IEnumerator FadeCanvas(float startAlpha, float endAlpha)
    {
        float elapsedTime = 0f;
        _text.alpha = startAlpha;

        while (elapsedTime < _appearDuration)
        {
            elapsedTime += Time.deltaTime;
            _text.alpha = Mathf.Lerp(startAlpha, endAlpha, elapsedTime / _appearDuration);
            yield return null;
        }

        _text.alpha = endAlpha;
    }
}

