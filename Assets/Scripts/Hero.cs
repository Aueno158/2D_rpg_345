using UnityEngine;

public class Hero : MonoBehaviour
{

[SerializeField]
    private string heroName;
    public string HeroName
    {
        get { return heroName; }
        set { heroName = value; }
    }

[SerializeField]
    private int level = 1;
    public int Level
    {
        get { return level; }
        set { level = value; }
    }

[SerializeField]
    private int curExp = 0;
    public int CurExp
    {
        get { return curExp; }
        set { curExp = value; }
    }

[SerializeField]
    private int curMP = 0;
    public int CurMP
    {
        get { return curMP; }
        set { curMP = value; }
    }

[SerializeField]
    private int curHP = 10;
    public int CurHP
    {
        get { return curHP; }
        set { curHP = value; }
    }

[SerializeField]
    private int maxHP = 0;
    public int MaxHP
    {
        get { return maxHP; }
        set { maxHP = value; }
    }

    [SerializeField]
    private int maxMP = 0;
    public int MaxMP
    {
        get { return maxMP; }
        set { maxMP = value; }
    }

[SerializeField]
    private int strength = 1;
    public int Strength
    {
        get { return strength; }
        set { strength = value; }
    }

[SerializeField]
    private int defence = 1;
    public int Defence
    {
        get { return defence; }
        set { defence = value; }
    }

[SerializeField]
    private int wpnPwr;
    public int WpnPwr
    {
        get { return wpnPwr; }
        set { wpnPwr = value; }
    }

[SerializeField]
    private int amrPwr;
    public int AmrPwr
    {
        get { return amrPwr; }
        set { amrPwr = value; }
    }

[SerializeField]
    private int eqWpnId;
    public int EqWpnId
    {
        get { return eqWpnId; }
        set { eqWpnId = value; }
    }

[SerializeField]
    private int eqAmrId ;
    public int EqAmrId { get { return eqAmrId; } set { eqAmrId = value; }  }

   
   [SerializeField]
   private Sprite charImage;
   public Sprite CharImage
   {
       get { return charImage; }
       set { charImage = value; }
   }

    // Update is called once per frame
    void Update()
    {
        
    }
}
