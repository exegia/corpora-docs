/// Manifest type in the corpora-py contract.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub enum CorpusType {
    /// `text`
    #[serde(rename = "text")]
    Text,
    /// `web`
    #[serde(rename = "web")]
    Web,
    /// `parallel`
    #[serde(rename = "parallel")]
    Parallel,
    /// `speech`
    #[serde(rename = "speech")]
    Speech,
    /// `docs`
    #[serde(rename = "docs")]
    Docs,
}
