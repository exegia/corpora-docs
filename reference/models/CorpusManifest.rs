/// The manifest.yml of a .corpus archive. The archive holds the manifest, the Text-Fabric dataset, the compiled cache and the version history; it contains neither the TEI nor the source file.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct CorpusManifest {
    /// Always "corpus".
    pub format: String,
    /// Display name.
    pub name: String,
    /// Document type the dataset was built with.
    pub document_type: DocumentType,
    /// Version of that document type.
    pub document_type_version: String,
    /// Slot node type of the dataset.
    pub slot_type: String,
    /// Main language as a BCP 47 tag.
    pub language: Option<String>,
    /// Licence statement.
    pub licence: Option<String>,
    /// Format of the original file.
    pub source_format: SourceFormat,
    /// SHA-256 of the original file, which is not in the archive.
    pub source_sha256: String,
    /// SHA-256 of the TEI the dataset was built from, which is not in the archive.
    pub tei_sha256: String,
    /// Name and version of each tool that produced the dataset.
    pub tools: std::collections::BTreeMap<String, String>,
}
