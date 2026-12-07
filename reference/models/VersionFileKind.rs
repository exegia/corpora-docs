/// Kind of change recorded in a corpus version.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub enum VersionFileKind {
    /// `added`
    #[serde(rename = "added")]
    Added,
    /// `modified`
    #[serde(rename = "modified")]
    Modified,
    /// `deleted`
    #[serde(rename = "deleted")]
    Deleted,
}
