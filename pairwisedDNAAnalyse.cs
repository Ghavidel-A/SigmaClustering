using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Bio;
using Bio.IO;
using Bio.Algorithms.Alignment;
using Bio.Algorithms.Alignment.MultipleSequenceAlignment;
using Bio.SimilarityMatrices;
using Bio.IO.FastA;

namespace PhylogeneticTree
{
    class pairwisedDNAAnalyse
    {
        public List<List<pairwisedDNA>> pairwisedDnaMatrix = new List<List<pairwisedDNA>>();
        public List<pairwisedDNAGraph> graphValues = new List<pairwisedDNAGraph>();

        public pairwisedDNAAnalyse(List<ISequence> seqList)
        {
            try
            {
                for (int i = 0; i < seqList.Count; i++)
                {
                    pairwisedDnaMatrix.Add(new List<pairwisedDNA>());
                    for (int j = 0; j < seqList.Count; j++)
                    {
                        if (i < j)
                        {
                            pairwisedDnaMatrix[i].Add(new pairwisedDNA(seqList[i], seqList[j]));
                        }
                        else
                        {
                            pairwisedDnaMatrix[i].Add(new pairwisedDNA());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public List<pairwisedDNAGraph> createDNAGraph(List<List<pairwisedDNA>> pairwisedDnaMatrix, gooneJensType gt, double intervals = 10)
        {
            try
            {
                List<pairwisedDNAGraph> graphValues = new List<pairwisedDNAGraph>();

                double maxXValue = getMaxValueInMatrix(pairwisedDnaMatrix);
                double minValue = 0;   // histogram axis starts at 0 (as in the original program)
                double difference = maxXValue - minValue;
                string xLabel = "";
                double yValue = 0;
                double xValue = 0, xValue_left=0, xValue_right=0;

                graphValues.Add(new pairwisedDNAGraph(0, "0", 0,0,0));
                if (intervals != -1)
                {
                    for (double i = minValue; i < intervals; i++)
                    {
                        if (i == 0)
                        {
                            xLabel = " <= " + Math.Round(minValue+(difference / intervals), 6);
                            xValue = Math.Round(minValue + (difference / intervals), 6);
                            xValue_left = 0;
                            xValue_right = minValue + (difference / intervals);   // exact bin edge (labels are rounded, edges are not)
                            yValue = getFrequency(pairwisedDnaMatrix, gt, (maxXValue / intervals), -1);
                        }
                        else if (i == intervals - 1)
                        {
                            xLabel = " > " + Math.Round(minValue + i * (difference / intervals), 6);
                            xValue = Math.Round(minValue + i * (difference / intervals), 6);
                            xValue_left = minValue + i * (difference / intervals);
                            xValue_right = maxXValue;                               // last bin is open-ended: (left, max]
                            yValue = getFrequency(pairwisedDnaMatrix, gt, -1, i * (maxXValue / intervals));
                        }
                        else
                        {
                            xLabel = " ( " + Math.Round(minValue + i * (difference / intervals), 6) + " - " + Math.Round(minValue + (i + 1) * (difference / intervals), 6) + " ] ";
                            xValue = Math.Round((minValue + i * (difference / intervals) + minValue + (i + 1) * (difference / intervals)) / 2, 6);
                            xValue_left = minValue + i * (difference / intervals);
                            xValue_right = minValue + (i + 1) * (difference / intervals);
                            yValue = getFrequency(pairwisedDnaMatrix, gt, (minValue + i * (difference / intervals)), minValue + (i + 1) * (difference / intervals));
                        }

                        graphValues.Add(new pairwisedDNAGraph(xValue, xLabel, yValue, xValue_left, xValue_right));
                    }
                }
                else
                {
                }

                return graphValues;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        // All statistics use each unordered pair (i < j) once; NaN/infinite distances (saturated K2P) are skipped.
        private List<double> pairValues(List<List<pairwisedDNA>> m)
        {
            List<double> vals = new List<double>();
            for (int i = 0; i < m.Count; i++)
                for (int j = i + 1; j < m.Count; j++)
                {
                    double d = m[i][j].k2pDistance;
                    if (!double.IsNaN(d) && !double.IsInfinity(d))
                        vals.Add(d);
                }
            return vals;
        }

        public double getMaxValueInMatrix(List<List<pairwisedDNA>> pairwisedDnaMatrix)
        {
            List<double> v = pairValues(pairwisedDnaMatrix);
            return v.Count == 0 ? 0 : v.Max();
        }

        public double getMinValueInMatrix(List<List<pairwisedDNA>> pairwisedDnaMatrix)
        {
            List<double> v = pairValues(pairwisedDnaMatrix);
            return v.Count == 0 ? 0 : v.Min();
        }

        public double getMean(List<List<pairwisedDNA>> pairwisedDnaMatrix)
        {
            List<double> v = pairValues(pairwisedDnaMatrix);
            return v.Count == 0 ? 0 : v.Average();
        }

        // Population variance of the pairwise distances (kept as in the original code: divide by the number of pairs).
        public double getVariance(List<List<pairwisedDNA>> pairwisedDnaMatrix)
        {
            List<double> v = pairValues(pairwisedDnaMatrix);
            if (v.Count == 0) return 0;
            double mean = v.Average();
            return v.Sum(x => (x - mean) * (x - mean)) / v.Count;
        }

        public double getStandardDeviation(List<List<pairwisedDNA>> pairwisedDnaMatrix)
        {
            return Math.Sqrt(getVariance(pairwisedDnaMatrix));
        }

        public double getCount(List<List<pairwisedDNA>> pairwisedDnaMatrix)
        {
            return pairValues(pairwisedDnaMatrix).Count;
        }

        public int getFrequency(List<List<pairwisedDNA>> pairwisedDnaMatrix, gooneJensType gt, double min = -1, double max = -1)
        {
            try
            {
                int freq = 0;
                for (int i = 0; i < pairwisedDnaMatrix.Count; i++)
                {
                    for (int j = 0; j < pairwisedDnaMatrix.Count; j++)
                    {
                        if (min != -1 && max != -1)
                        {
                            if ((pairwisedDnaMatrix[i][j].k2pDistance > min) && (pairwisedDnaMatrix[i][j].k2pDistance <= max) && pairwisedDnaMatrix[i][j].gType == gt)
                            {
                                freq++;
                            }
                        }
                        else if (min != -1 && max == -1)
                        {
                            if ((pairwisedDnaMatrix[i][j].k2pDistance <= min) && pairwisedDnaMatrix[i][j].gType == gt)
                            {
                                freq++;
                            }
                        }
                        else if (min == -1 && max != -1)
                        {
                            if ((pairwisedDnaMatrix[i][j].k2pDistance > max) && pairwisedDnaMatrix[i][j].gType == gt)
                            {
                                freq++;
                            }
                        }
                    }
                }

                return freq;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        // Lists the sequence pairs of ONE histogram bin, using exactly the same bin rule as createDNAGraph/getFrequency:
        // first bin (left <= 0): 0 <= d <= right; every other bin: left < d <= right. Each pair is listed once (i < j);
        // pairs with undefined (saturated) distance are not listed. All classes are returned; the grid colours them.
        public List<pairwisedDNA> getSeqsBetween(double leftValue, double rightValue)
        {
            try
            {
                int rowID = 1;
                List<pairwisedDNA> retList = new List<pairwisedDNA>();
                for (int i = 0; i < pairwisedDnaMatrix.Count; i++)
                {
                    for (int j = i + 1; j < pairwisedDnaMatrix.Count; j++)
                    {
                        pairwisedDNA pw = pairwisedDnaMatrix[i][j];
                        double d = pw.k2pDistance;
                        if (double.IsNaN(d) || double.IsInfinity(d))
                            continue;
                        bool inBin = leftValue <= 0 ? (d <= rightValue) : (d > leftValue && d <= rightValue);
                        if (inBin)
                        {
                            pw.rowID = rowID++;
                            retList.Add(pw);
                        }
                    }
                }

                return retList;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }

    public class pairwisedDNAGraph
    {
        private double XValue = 0;
        private string XLabel = "";
        public double XValue_left = 0;
        public double XValue_right = 0;
        private double YValue = 0;

        public pairwisedDNAGraph(double _XValue, string _XLabel, double _YValue, double _xValue_left, double _xValue_right)
        {
            XValue = _XValue;
            XLabel = _XLabel;
            YValue = _YValue;
            XValue_left = _xValue_left;
            XValue_right = _xValue_right;
        }

        public double X_VALUE
        {
            get { return XValue; }
            set { XValue = value; }
        }

        public string X_LABEL
        {
            get { return XLabel; }
            set { XLabel = value; }
        }

        public double Y_VALUE
        {
            get { return YValue; }
            set { YValue = value; }
        }
    }

    public class pairwisedDNA
    {
        public ISequence seq1, seq2;
        public double k2pDistance = 0;
        public gooneJensType gType = gooneJensType.unKnown;
        public int rowID = 0;

        public pairwisedDNA()
        {

        }

        public pairwisedDNA(ISequence _seq1, ISequence _seq2)
        {
            seq1 = _seq1;
            seq2 = _seq2;

            k2pDistance = calcK2PDistance(seq1, seq2);
            gType = getGooneType(seq1, seq2);
        }

        public double calcK2PDistance(ISequence seq1, ISequence seq2)
        {
            try
            {
                dnaSequenceUtil dsuc = new dnaSequenceUtil();
                int len = (int)dsuc.findMinSequenceLength(new List<ISequence>() { seq1, seq2 });
                double transitions = 0, transversions = 0, valid = 0;
                for (int i = 0; i < len; i++)
                {
                    char x = char.ToUpper((char)seq1[i]);
                    char y = char.ToUpper((char)seq2[i]);
                    if ("ACGT".IndexOf(x) < 0 || "ACGT".IndexOf(y) < 0)
                        continue;                      // pairwise deletion of gaps / ambiguity codes
                    valid++;
                    if (x == y)
                        continue;
                    bool purineX = (x == 'A' || x == 'G');
                    bool purineY = (y == 'A' || y == 'G');
                    if (purineX == purineY)
                        transitions++;                 // A<->G or C<->T
                    else
                        transversions++;
                }
                if (valid == 0)
                    return double.NaN;
                double P = transitions / valid;
                double Q = transversions / valid;
                double a = 1 - 2 * P - Q;
                double b = 1 - 2 * Q;
                if (a <= 0 || b <= 0)
                    return double.NaN;                 // saturated: K2P distance undefined
                return 0.5 * Math.Log(1 / a) + 0.25 * Math.Log(1 / b);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public gooneJensType getGooneType(ISequence seq1, ISequence seq2)
        {
            try
            {
                gooneJensType gt = gooneJensType.unKnown;

                dnaSequenceUtil dsc = new dnaSequenceUtil();
                string[] seq1ID = dsc.getAbbrID(seq1).Split('_');
                string[] seq2ID = dsc.getAbbrID(seq2).Split('_');

                if (seq1ID.Count() == 3 && seq2ID.Count() == 3)
                {
                    if (seq1ID[1] == seq2ID[1])
                    {
                        if (seq1ID[2] == seq2ID[2])
                            gt = gooneJensType.daroon_goone;
                        else
                            gt = gooneJensType.bein_goone;
                    }
                    else
                        gt = gooneJensType.bein_jens;
                }
                return gt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public ISequence SEQ_1 { get { return seq1; } set { seq1 = value; } }
        public string SEQ_1_ID { get { return seq1.ID; }}
        public ISequence SEQ_2 { get { return seq2; } set { seq2 = value; } }
        public string SEQ_2_ID { get { return seq2.ID; }}
        public double K2P_DISTANCE { get { return k2pDistance; } set { k2pDistance = value; } }
        public gooneJensType G_TYPE { get { return gType; } set { gType = value; } }
        public int ROW_ID { get { return rowID; } set { rowID = value; } }
    }

    public enum gooneJensType
    {
        daroon_goone,
        bein_goone,
        bein_jens,
        unKnown
    }
}


