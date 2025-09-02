using System;

public class SemVer : IComparable<SemVer>{

    #region Public Fields

    public int Major;
    public int Minor;
    public int Patch;
    public string Label; // alpha, beta, rc
    public int LabelNumber;

    #endregion

    #region Serialized Fields

    #endregion

    #region Private & Protected Fields

    #endregion

    #region Constructors

    public SemVer(string version){
        // Example version: "2.0.0-beta.3"
        var parts = version.Split('-');
        var numbers = parts[0].Split('.');
        Major = int.Parse(numbers[0]);
        Minor = int.Parse(numbers[1]);
        Patch = int.Parse(numbers[2]);

        if(parts.Length > 1){
            var labelParts = parts[1].Split('.');
            Label = labelParts[0];
            if(labelParts.Length > 1)
                LabelNumber = int.Parse(labelParts[1]);
        }
    }

    #endregion

    #region Unity Methods

    #endregion

    #region Public Methods

    public int CompareTo(SemVer other){
        if(Major != other.Major) return Major.CompareTo(other.Major);
        if(Minor != other.Minor) return Minor.CompareTo(other.Minor);
        if(Patch != other.Patch) return Patch.CompareTo(other.Patch);

        int thisRank = GetLabelRank(Label);
        int otherRank = GetLabelRank(other.Label);
        if(thisRank != otherRank) return thisRank.CompareTo(otherRank);

        return LabelNumber.CompareTo(other.LabelNumber);
    }

    #endregion

    #region Private & Protected Methods

    private int GetLabelRank(string label){
        if(string.IsNullOrEmpty(label)) return 3; // release is highest
        if(label == "alpha") return 0;
        if(label == "beta") return 1;
        if(label == "rc") return 2;
        return 4;
    }

    #endregion

    #region Event Trigger Methods

    #endregion

}