/// Neutral semantic classification of source inline markup.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub enum InlineKind {
    /// `emphasis`
    #[serde(rename = "emphasis")]
    Emphasis,
    /// `strong`
    #[serde(rename = "strong")]
    Strong,
    /// `quote`
    #[serde(rename = "quote")]
    Quote,
    /// `note`
    #[serde(rename = "note")]
    Note,
    /// `reference`
    #[serde(rename = "reference")]
    Reference,
    /// `foreign`
    #[serde(rename = "foreign")]
    Foreign,
    /// `term`
    #[serde(rename = "term")]
    Term,
    /// `correction`
    #[serde(rename = "correction")]
    Correction,
    /// `supplied`
    #[serde(rename = "supplied")]
    Supplied,
    /// `unclear`
    #[serde(rename = "unclear")]
    Unclear,
    /// `other`
    #[serde(rename = "other")]
    Other,
}
