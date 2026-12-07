/// One changed file in a corpus version.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct CorpusVersionFile {
    /// File path.
    pub path: String,
    /// Change kind.
    pub kind: VersionFileKind,
}
