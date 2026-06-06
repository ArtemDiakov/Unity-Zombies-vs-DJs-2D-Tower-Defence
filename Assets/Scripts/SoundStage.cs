using UnityEngine;
using System.Collections;

public class SoundStage : MonoBehaviour
{
    public Sprite closedSprite;
    public Sprite halfSprite;
    public Sprite openSprite;

    public float musicDuration = 10f;
    public float frameTime = 0.20f;

    private bool isPlaying = false;
    private SpriteRenderer sr;
    private Coroutine animationRoutine;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        StartCoroutine(StartMusic());
    }

    IEnumerator StartMusic()
    {
        isPlaying = true;

        animationRoutine = StartCoroutine(PlayAnimation());

        yield return new WaitForSeconds(10f);

        isPlaying = false;

        if (animationRoutine != null)
            StopCoroutine(animationRoutine);

        sr.sprite = closedSprite;
    }


    IEnumerator PlayAnimation()
    {
        while (isPlaying)
        {
            sr.sprite = closedSprite;
            yield return new WaitForSeconds(frameTime);

            sr.sprite = halfSprite;
            yield return new WaitForSeconds(frameTime);

            sr.sprite = openSprite;
            yield return new WaitForSeconds(frameTime);

            sr.sprite = halfSprite;
            yield return new WaitForSeconds(frameTime);
        }
    }

    public bool IsPlaying()
    {
        return isPlaying;
    }
}
