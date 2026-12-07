/// Formats the conversion service accepts; .xml routes to tei (corpora-py#105).
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub enum SourceFormat {
    /// `epub`
    #[serde(rename = "epub")]
    Epub,
    /// `html`
    #[serde(rename = "html")]
    Html,
    /// `tei`
    #[serde(rename = "tei")]
    Tei,
    /// `pdf`
    #[serde(rename = "pdf")]
    Pdf,
    /// `plain`
    #[serde(rename = "plain")]
    Plain,
    /// `tf_zip`
    #[serde(rename = "tf_zip")]
    TfZip,
    /// `tei_zip`
    #[serde(rename = "tei_zip")]
    TeiZip,
}
