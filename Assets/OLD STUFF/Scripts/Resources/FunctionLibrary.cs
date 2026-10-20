using UnityEngine;

public static class FunctionLibrary
{

    //private static float twoPi = Mathf.PI * 2;

    #region Position Binding Functions
    public static System.Func<float, Vector2> PbCircle(float radius) {

        // spawnindexratiocircle is expected for this one
        // so multiply t ([0, 1-ish] by 2pi) 

        return PbCircleFrac(0, 360, radius);
    }

    public static System.Func<float, Vector2> PbCircleFrac(float arcStartDegs, float arcEndDegs, float radius)
    {

        // spawnindexratioarc is expected for this one

        float startRads = (arcStartDegs + HCEntityInstance.ZERO_ANGLE_OFFSET) * Mathf.Deg2Rad;
        float endRads = (arcEndDegs + HCEntityInstance.ZERO_ANGLE_OFFSET) * Mathf.Deg2Rad;

        return (float t) => 
        {
            return new Vector2(Mathf.Cos(startRads + t * (endRads - startRads)) * radius, Mathf.Sin(startRads + t * (endRads - startRads)) * radius);
        };
    }


    public static System.Func<float, Vector2> SinPosition( bool horizontal, float min, float max, float frequency, AngleMode angleInputMode = AngleMode.Degs)
    {
        return (float t) =>
        {
            float val = SinHelper(t * (angleInputMode == AngleMode.Degs ? Mathf.Deg2Rad : 1), min, max, frequency);
            return new Vector2(val * (horizontal ? 1 : 0), val * (horizontal ? 0 : 1));
        };
    }
    #endregion

    #region Float Binding Functions

    public static System.Func<float, float> Sin(float min, float max, float frequency = 1, AngleMode angleInputMode = AngleMode.Degs)
    {
        return (float t) =>
        {
            return SinHelper(t * (angleInputMode == AngleMode.Degs ? Mathf.Deg2Rad : 1), min, max, frequency);
        };
    }

    #endregion

    #region Helper Functions

    public static float SinHelper(float t, float min, float max, float frequency = 1)
    {
        return Utilities.Map(Mathf.Sin(t * frequency), -1, 1, min, max);
    }

    #endregion
}

#region Enums

// TODO later: have a universal anglemode that you can switch from anywhere with a construction command
public enum AngleMode
{
    Degs, Rads
}

#endregion