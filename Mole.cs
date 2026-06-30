using System.Collections;
using UnityEngine;

public class Mole : MonoBehaviour
{
    [SerializeField] private ParticleSystem hitEffect;

    public float hiddenY = -1f;
    public float visibleY = 0.3f;

    bool isUp;
    bool isHit;

    Vector3 startPos;
    Vector3 targetPos;

    void Start()
    {
        startPos = transform.localPosition;
        targetPos = startPos;
        StartCoroutine(MoleRoutine());
    }

    void Update()
    {
        transform.localPosition =
            Vector3.MoveTowards(
                transform.localPosition,
                targetPos,
                4f * Time.deltaTime);
    }

    IEnumerator MoleRoutine() //ŽžŠÔ‘Ò‚¿
    {
        while (true)
        {
            yield return new WaitForSeconds(
            Random.Range(1f, 3f)
            / GameManager.Instance.speedMultiplier);

            Show();

            yield return new WaitForSeconds(
            Random.Range(0.5f, 2f)
            / GameManager.Instance.speedMultiplier);

            Hide();
        }
    }

    void Show()
    {

        Debug.Log("Show");
        isUp = true;
        isHit = false;

        targetPos = startPos + Vector3.up * 30.0f;
    }

    void Hide()
    {

        Debug.Log("Hide");
        isUp = false;

        targetPos = startPos;
    }

    public void Hit()
    {
        Debug.Log("Hit");
        if (!isUp || isHit) return;

        isHit = true;

        hitEffect.Play();

        GameManager.Instance.AddScore(1);

        transform.localPosition = startPos;
        targetPos = startPos;
        isUp = false;
    }
}