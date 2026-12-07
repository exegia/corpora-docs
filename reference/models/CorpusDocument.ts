/** Corpus archive imported into a project, with conversion metadata from the corpora-py contract. */
export interface CorpusDocument {
  /** Record identity. */
  id: string
  /** Owning project. */
  projectId: string
  /** Corpus name. */
  name: string
  /** Origin: upload or huggingface. */
  source: CorpusSource
  /** Storage path for uploads, the full URL for Hugging Face. */
  path: string
  /** Original filename. */
  filename: string | null
  /** Conversion job id for explore routes; null on uploads. */
  jobId: string | null
  /** Upload time. */
  uploadedAt: string
  /** Manifest type; null on legacy rows. */
  corpusType: CorpusType | null
  /** source_format as sent to POST /convert (text-fabric, tei, ...). */
  sourceFormat: string | null
  /** Licence from the manifest. */
  licence: string | null
  /** Language from the manifest. */
  language: string | null
  /** Archive size in bytes. */
  sizeBytes: number | null
  /** Document count. */
  docsCount: number | null
  /** Total node count. */
  nodes: number | null
  /** Total word count. */
  words: number | null
  /** Processing status. */
  status: DocumentStatus | null
  /** Conversion completion time. */
  convertedAt: string | null
  /** Manifest description, captured at conversion time. */
  description: string | null
  /** toc.yml section rows captured at conversion time. */
  toc: CorpusTocSection[] | null
}
