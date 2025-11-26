/////////////////////////////////////////////////////////////////////////////////
//
//	Enum_HexBorder.cs
//	Автор: MaximGodyna
//  GitHub: https://github.com/MrWorner
//	
//	Описание:	Энумераторы высоты
//			    
/////////////////////////////////////////////////////////////////////////////////

namespace MG_HexGameTBS.Height
{
    public enum HeightDirection //направление границы
    {
        None, A, B, C, D, E, F, AB, AC, AD, AE, AF, BC, BD, BE, BF, CD, CE, CF, DE, DF, EF, ABC, ABD, ABE, ABF, ACD, ACE, ACF,
        ADE, ADF, AEF, BCD, BCE, BCF, BDE, BDF, BEF, CDE, CDF, CEF, DEF, CDEF, BDEF, BCEF, BCDF, BCDE, ADEF, ACEF, ACDF, ACDE,
        ABEF, ABDF, ABDE, ABCF, ABCE, ABCD, BCDEF, ACDEF, ABDEF, ABCEF, ABCDF, ABCDE, ABCDEF
    }
}

//public enum BorderOneSide { A, B, C, D, E, F }
//public enum BorderTwoSides { AB, AC, AD, AE, AF, BC, BD, BE, BF, CD, CE, CF, DE, DF, EF }
//public enum BorderThreeSides { ABC, ABD, ABE, ABF, ACD, ACE, ACF, ADE, ADF, AEF, BCD, BCE, BCF, BDE, BDF, BEF, CDE, CDF, CEF, DEF }
//public enum BorderFourSides { CDEF, BDEF, BCEF, BCDF, BCDE, ADEF, ACEF, ACDF, ACDE, ABEF, ABDF, ABDE, ABCF, ABCE, ABCD }
//public enum BorderFiveSides { BCDEF, ACDEF, ABDEF, ABCEF, ABCDF, ABCDE }
//public enum BorderSixSides { ABCDEF }
//public enum BorderZeroSides { None }