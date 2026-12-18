# σ-Clustering (SigmaClustering)

Windows desktop application that builds rooted **maximum-parsimony trees** from DNA sequences with a
cluster-based version of stepwise addition (ISWA, *improved stepwise addition*), and analyses **DNA-barcode
distances** (K2P distance matrix and barcoding-gap graph).

> Status: research software. [[Add the paper reference / DOI here when available.]]

## What it does
- **Tree construction.** Sequences are inserted one by one. Each new sequence is aligned to the consensus of every
  cluster and is placed only among the leaves of the best-matching cluster (Fitch parsimony). A cluster is split when its
  variance (mean squared distance of its sequences to the cluster consensus) exceeds a threshold. The classical
  stepwise-addition method can be run on the same data and the same insertion order for comparison.
- **Output.** Text/graphic trees, image and PDF export, and **Newick files** of the complete trees, written next to the
  input file as `<input>.ISWA.nwk` and `<input>.SW.nwk`.
- **Barcoding module.** K2P distance matrix (gaps and ambiguity codes ignored pairwise) and a graph with the number of
  sequence pairs per distance interval for intraspecific, interspecific and intergeneric pairs. The class of a pair is
  read from the sequence identifiers (species and genus), so identifiers must contain genus and species.

[[Insert 2–4 screenshots here, e.g. docs/screenshot_sequences.png, docs/screenshot_graph.png]]

## Requirements
- Windows 10 or later, x86 build
- Visual Studio 2022 with the .NET Framework 4.8 developer pack
- Third-party libraries (see below)

## Build
1. Clone the repository.
2. Open `PhylogeneticTree.sln` in Visual Studio.
3. Select **Release / x86** and build. All references must resolve to the `Libraries` folder (no machine-specific paths).
4. Run `bin\Release\PhylogeneticTree.exe`.

[[Optional: precompiled binaries are available under Releases.]]

## Quick start
1. File → Open a FASTA file (for example from `datasets/`).
2. Press **Run** (play button) to build the trees. Results appear in the *Result* tab, Newick files next to the input.
3. Press the **Distance Matrix** button (or open the *Distance Matrix* / *Graph* tab) for the K2P matrix and the barcoding-gap graph.
   Clicking a point of the graph lists the sequence pairs of that distance interval.

## Main settings
| Setting | Meaning | Default |
|---|---|---|
| Threshold size (variance) | A cluster is split when its variance exceeds this value | 0.002 |
| Presence percentage | Minimum share of a base in a column to enter the consensus | [[value]] |
| Gap open / extend penalty | Alignment penalties used to choose the cluster | -4 / -1 |
| Interval (Graph tab) | Number of distance intervals of the histogram | 100 |

The insertion order is a seeded random permutation (`RandomSeed` in `Form1.cs`), identical for ISWA and the classical method.

## Dependencies
| Library | Version | Licence | Use |
|---|---|---|---|
| .NET Bio (`Bio.dll`, `Bio.IO.dll`, `Bio.Pamsam.dll`) | 1.1 | [[check]] | FASTA parsing, alignment |
| OxyPlot | [[version]] | [[check]] | plots |
| PdfSharp | [[version]] | [[check]] | PDF export |
| .NET Framework 4.8 | | | runtime (includes System.Windows.Forms.DataVisualization) |

## Example and benchmark data
- `datasets/`: example FASTA files.
- `benchmark/`: simulated barcode datasets with a known true tree, plus `simulate.py` and `evaluate.py`
  (Robinson–Foulds distance and parsimony score). See `benchmark/README.md`.

## Known limitations
- Windows only; sequences are assumed to be aligned (they are truncated to the shortest length).
- Sequence numbers are stored with 4 digits (at most 9,999 sequences); the distance matrix is limited to 600 sequences.
- The tree is a heuristic result and can have a higher parsimony score than the classical method.
- Species and genus for the barcoding graph come from the identifiers.

## Citation
[[Author(s). σ-Clustering: ... Bioinformatics (year). DOI]] — see also `CITATION.cff`.

## Licence
[[Licence name]] — see `LICENSE`.

## Contact
[[Name, e-mail]]
