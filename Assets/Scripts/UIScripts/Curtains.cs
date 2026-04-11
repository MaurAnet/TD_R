using System.Collections;
using UnityEngine;

public class Curtains : MonoBehaviour
{
    [SerializeField] private RectTransform _leftCurtain;
    [SerializeField] private RectTransform _rightCurtain;

    [SerializeField] private Vector2 _leftClosedPosition;
    [SerializeField] private Vector2 _rightClosedPosition;

    [SerializeField] private Vector2 _leftOpenPosition;
    [SerializeField] private Vector2 _rightOpenPosition;

    [SerializeField] private float _moveSpeed = 800f;

    private void Start(){
        StartCoroutine(StartDelay());
    }

    IEnumerator StartDelay(){
        yield return new WaitForSecondsRealtime(1f);
        StartCoroutine(OpenAtSceneStart());
    }

    private IEnumerator OpenAtSceneStart(){
        Time.timeScale = 0f;

        _leftCurtain.anchoredPosition = _leftClosedPosition;
        _rightCurtain.anchoredPosition = _rightClosedPosition;

        yield return StartCoroutine(OpenCurtains());

        //turns off curtains so it doesn't block UI
        _leftCurtain.gameObject.SetActive(false);
        _rightCurtain.gameObject.SetActive(false);

        yield return new WaitForSecondsRealtime(2f);

        Time.timeScale = 1f;

        WaveManager.Instance.StartWaves();
    }

    public IEnumerator OpenCurtains(){
        while (Vector2.Distance(_leftCurtain.anchoredPosition, _leftOpenPosition) > 1f){
            _leftCurtain.anchoredPosition = Vector2.MoveTowards(
                _leftCurtain.anchoredPosition,
                _leftOpenPosition,
                _moveSpeed * Time.unscaledDeltaTime
            );

            _rightCurtain.anchoredPosition = Vector2.MoveTowards(
                _rightCurtain.anchoredPosition,
                _rightOpenPosition,
                _moveSpeed * Time.unscaledDeltaTime
            );

            yield return null;
        }
    }

    public IEnumerator CloseCurtains(){
        //enables curtains
        _leftCurtain.gameObject.SetActive(true);
        _rightCurtain.gameObject.SetActive(true);

        yield return new WaitForSecondsRealtime(2f);

        //closing curtains should be faster
        float speed = _moveSpeed * 4;

        while (Vector2.Distance(_leftCurtain.anchoredPosition, _leftClosedPosition) > 1f){
            _leftCurtain.anchoredPosition = Vector2.MoveTowards(
                _leftCurtain.anchoredPosition,
                _leftClosedPosition,
                speed * Time.unscaledDeltaTime
            );

            _rightCurtain.anchoredPosition = Vector2.MoveTowards(
                _rightCurtain.anchoredPosition,
                _rightClosedPosition,
                speed * Time.unscaledDeltaTime
            );

            yield return null;
        }
    }
}