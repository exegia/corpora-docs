/// Origin of a corpus document.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub enum CorpusSource {
    /// `upload`
    #[serde(rename = "upload")]
    Upload,
    /// `huggingface`
    #[serde(rename = "huggingface")]
    Huggingface,
}
