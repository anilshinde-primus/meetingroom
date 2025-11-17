namespace DocDigiSign.WebForms
{
    internal class PaperSize
    {
        string[] PText = {"[  A0 ]  mm [ 841 x 1189 ] In [ 33.1 x 46.8 ]","[  A1 ]  mm [ 594 x 841 ] In [ 23.4 x 33.1 ]","[  A2 ]  mm [ 420 x 594 ] In [ 16.5 x 23.4 ]",
                          "[  A3 ]  mm [ 297 x 420 ] In [ 11.7 x 16.5 ]","[  A4 ]  mm [ 210 x 297 ] In [ 8.3 x 11.7 ]","[  A5 ]  mm [ 148 x 210 ] In [ 5.8 x 8.3 ]",
                          "[  A6 ]  mm [ 105 x 148 ] In [ 4.1 x 5.8 ]","[  A7 ]  mm [ 74 x 105 ] In [ 2.9 x 4.1 ]","[  A8 ]  mm [ 52 x 74 ] In [ 2.0 x 2.9 ]",
                          "[  A9 ]  mm [ 37 x 52 ] In [ 1.5 x 2.0 ]","[  A10 ]  mm [ 26 x 37 ] In [ 1.0 x 1.5 ]","[  B0 ]  mm [ 1000 x 1414 ] In [ 39.4 x 55.7 ]",
                          "[  B1 ]  mm [ 707 x 1000 ] In [ 27.8 x 39.4 ]","[  B2 ]  mm [ 500 x 707 ] In [ 19.7 x 27.8 ]","[  B3 ]  mm [ 353 x 500 ] In [ 13.9 x 19.7 ]",
                          "[  B4 ]  mm [ 250 x 353 ] In [ 9.8 x 13.9 ]","[  B5 ]  mm [ 176 x 250 ] In [ 6.9 x 9.8 ]","[  B6 ]  mm [ 125 x 176 ] In [ 4.9 x 6.9 ]",
                          "[  B7 ]  mm [ 88 x 125 ] In [ 3.5 x 4.9 ]","[  B8 ]  mm [ 62 x 88 ] In [ 2.4 x 3.5 ]","[  B9 ]  mm [ 44 x 62 ] In [ 1.7 x 2.4 ]",
                          "[  B10 ]  mm [ 31 x 44 ] In [ 1.2 x 1.7 ]","[  C0 ]  mm [ 917 x 1297 ] In [ 36.1 x 51.1 ]","[  C1 ]  mm [ 648 x 917 ] In [ 25.5 x 36.1 ]",
                          "[  C2 ]  mm [ 458 x 648 ] In [ 18.0 x 25.5 ]","[  C3 ]  mm [ 324 x 458 ] In [ 12.8 x 18.0 ]","[  C4 ]  mm [ 229 x 324 ] In [ 9.0 x 12.8 ]",
                          "[  C5 ]  mm [ 162 x 229 ] In [ 6.4 x 9.0 ]","[  C6 ]  mm [ 114 x 162 ] In [ 4.5 x 6.4 ]","[  C7 ]  mm [ 81 x 114 ] In [ 3.2 x 4.5 ]",
                          "[  C8 ]  mm [ 57 x 81 ] In [ 2.2 x 3.2 ]","[  C9 ]  mm [ 40 x 57 ] In [ 1.6 x 2.2 ]"};
        float[] Height = { 46.8f, 33.1f, 23.4f, 16.5f, 11.7f, 8.3f, 5.8f, 4.1f, 2.9f, 2.0f, 1.5f, 55.7f, 39.4f, 27.8f, 19.7f, 13.9f, 9.8f, 6.9f, 4.9f, 3.5f, 2.4f, 1.7f, 51.1f, 36.1f, 25.5f, 18.0f, 12.8f, 9.0f, 6.4f, 4.5f, 3.2f, 2.2f };
        float[] Width = { 33.1f, 23.4f, 16.5f, 11.7f, 8.3f, 5.8f, 4.1f, 2.9f, 2.0f, 1.5f, 1.0f, 39.4f, 27.8f, 19.7f, 13.9f, 9.8f, 6.9f, 4.9f, 3.5f, 2.4f, 1.7f, 1.2f, 36.1f, 25.5f, 18.0f, 12.8f, 9.0f, 6.4f, 4.5f, 3.2f, 2.2f, 1.6f };
        public float PHeight(int ind)
        { return Height[ind] * 25.4f; }
        public float PWidth(int ind)
        { return Width[ind] * 25.4f; }
        public int Length()
        { return PText.Length; }
        public string Text(int ind)
        { return PText[ind]; }
    }
}