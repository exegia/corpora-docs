/// Workflow status for a project.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub enum ProjectStatus {
    /// `draft`
    #[serde(rename = "draft")]
    Draft,
    /// `started`
    #[serde(rename = "started")]
    Started,
    /// `ready-for-review`
    #[serde(rename = "ready-for-review")]
    ReadyForReview,
    /// `published`
    #[serde(rename = "published")]
    Published,
    /// `failed`
    #[serde(rename = "failed")]
    Failed,
}
