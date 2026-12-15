/// Document type that drives conversion. Each value names a data file in contracts/document-types/v1/.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub enum DocumentType {
    /// `book`
    #[serde(rename = "book")]
    Book,
    /// `scripture`
    #[serde(rename = "scripture")]
    Scripture,
    /// `document`
    #[serde(rename = "document")]
    Document,
    /// `letter`
    #[serde(rename = "letter")]
    Letter,
}
