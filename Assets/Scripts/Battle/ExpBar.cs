using System.Collections;
using UnityEngine;

public class ExpBar : MonoBehaviour
{
    [SerializeField] GameObject exp;
    [SerializeField] float fillSpeed = 0.5f;

    public void SetExp(float expNormalized)
    {
        exp.transform.localScale = new Vector3(Mathf.Clamp01(expNormalized), 1f, 1f);
    }

    public IEnumerator SetExpSmooth(float newExp)
    {
        newExp = Mathf.Clamp01(newExp);
        float cur = exp.transform.localScale.x;

        while (cur < newExp)
        {
            cur = Mathf.MoveTowards(cur, newExp, fillSpeed * Time.deltaTime);
            exp.transform.localScale = new Vector3(cur, 1f, 1f);
            yield return null;
        }

        exp.transform.localScale = new Vector3(newExp, 1f, 1f);
    }
}