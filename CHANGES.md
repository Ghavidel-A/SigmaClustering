# σ-Clustering – step 1 patch (December 2026)

Copy the three .cs files over the ones in your project (keep backups), then Rebuild Solution.
Checked here: cluster.cs and the K2P/statistics code compile and pass small tests with stubbed Bio types;
Form1.cs passes a syntax parse. Form1.cs has NOT been compiled/run against the real Bio and PdfSharp libraries – please test it.

## Form1.cs
1. Removed the expiry check (DateTime 2027-06-29) in Form1_Load.
2. Fair comparison: both algorithms now use the SAME insertion order from a deterministic Fisher–Yates shuffle
   (field `RandomSeed`, default 12345). Before: original = random order, improved = file order. Tie-breaking Random is seeded too.
   Change `RandomSeed` to repeat experiments with other orders.
3. Full-tree Newick export: after each run the complete tree (all clusters joined) is written next to the dataset as
   `<dataset>.SW.nwk` (traditional) and `<dataset>.ISWA.nwk` (improved), falling back to My Documents if the folder is read-only.
4. updateConsensus: bug fix – if the new sequence had a symbol such as N or '-' against A/C/G/T, the column was dropped and
   the consensus shifted. Now the column is kept as N.
5. New switch `UseIncrementalConsensus` (default true = previous behaviour: ambiguity codes are merged incrementally).
   false = consensus recomputed with the presence-percentage rule, as in the thesis (p. 49). Please benchmark both.
6. cluster.MaxLeaves is set to (number of sequences + 2).

## cluster.cs
1. Leaf array no longer limited to 150 (was an IndexOutOfRange crash for larger datasets). Sequence length no longer limited to 20,000.
2. fillLeaves bug (`leaves[k] = -1` -> `leaves[i] = -1`).
3. dist(): 'N' versus another symbol returned 1.0 for A/C/G-type letters but 0.75 for T/R/S/…; now always 0.75.
   NOTE: this changes the variance values, so the default VarianceThreshold (0.002) may need re-tuning.

## pairwisedDNAAnalyse.cs
1. Min/max/mean/variance/SD now use each pair (i<j) once. Before, the zero diagonal and lower triangle were included, so
   mean and variance were too small.
2. K2P: only sites where both bases are A/C/G/T are used (gaps/ambiguity codes removed); saturated pairs return NaN
   instead of ±infinity/exception; NaN pairs are ignored in the statistics. Histogram axis still starts at 0.

## Not changed (still open)
- PS() is string based and slow; calculateDistance builds a PAMSAM aligner per pair.
- IDLength Substring crashes if an ID is shorter than IDLength.
- Species/genus classes need IDs like `xxx_Genus_species`.
- Distance matrix is limited to 600 sequences; 4-digit IDs limit trees to 9,999 sequences.
