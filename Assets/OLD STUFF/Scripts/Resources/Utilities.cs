using UnityEngine;
using TMPro;

public static class Utilities
{
    public static float VectorToAngle(Vector2 v)
    {
        return Mathf.Atan2(v.y, v.x) * Mathf.Rad2Deg - HCEntityInstance.ZERO_ANGLE_OFFSET;
    }

    public static float GetRangeValue(Vector2 range, float ratio)
    {
        return range.x + (range.y - range.x) * ratio;
    }
    public static Vector2 AngleToVector(float angle)
    {
        float rads = (angle + HCEntityInstance.ZERO_ANGLE_OFFSET) * Mathf.Deg2Rad;
        return new Vector2(Mathf.Cos(rads), Mathf.Sin(rads));
    }

    public static LTDescr Wait(GameObject g, float time)
    {
        return LeanTween.value(g, 0, 1, time);
    }

    public static void DestroyAllChildren(this Transform t)
    {
        for (int i = 0; i < t.childCount; i++)
        {
            Transform child = t.GetChild(i);
            GameObject.Destroy(child.gameObject);
        }
    }

    public static LTDescr TypeWriter(TextMeshProUGUI tm, string text, float timePerLetter = 0.05f)
    {

        float totalTime = (text.Length + 1) * timePerLetter;
        float next = timePerLetter;
        int currentStrLength = 0;
        string builtString = "";

        tm.text = builtString;

        return LeanTween.value(tm.gameObject, 0, totalTime, totalTime).setOnUpdate((float val) =>
        {
            if (val >= next)
            {
                currentStrLength++;
                currentStrLength = Mathf.Min(currentStrLength, text.Length);
                builtString = text.Substring(0, currentStrLength);
                tm.text = builtString;

                next = timePerLetter * (currentStrLength + 1);
            }
        });
    }

    public static float Map(float value, float range1Min, float range1Max, float range2Min, float range2Max)
    {
        return range2Min + ((value - range1Min) / (range1Max - range1Min)) * (range2Max - range2Min);
    }

    /// <summary>
    /// Rotates the given point {degrees} degrees around the Z axis. NOTE: EXPECTS ADJUSTED ANGLES (add ZERO_ANGLE_OFFSET first)
    /// </summary>
    /// <param name="point"></param>
    /// <param name="degrees"></param>
    /// <returns></returns>
    public static Vector2 RotatePoint(Vector2 point, float degrees)
    {
        float rads = degrees * Mathf.Deg2Rad;
        Vector2 outPoint = new Vector2(point.x * Mathf.Cos(rads) - point.y * Mathf.Sin(rads), point.x * Mathf.Sin(rads) + point.y * Mathf.Cos(rads));
        return outPoint;
    }

    public static Vector3 ReflectPoint(Vector3 point, Vector3 axis)
    {
        float degs = Vector3.SignedAngle(point, axis, Vector3.forward);

        return Quaternion.AngleAxis(degs * 2, Vector3.forward) * point;
    }

    public static LTDescr FadeText(TextMeshProUGUI text, float to, float time)
    {
        return LeanTween.value(text.gameObject, text.color.a, to, time).setOnUpdate((float val) =>
        {
           Color c = text.color;
           c.a = val;
           text.color = c; 
        });
    }

}
