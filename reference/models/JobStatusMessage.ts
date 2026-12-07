/** ConversionJob.to_dict() - identical shape for polling and WS frames. */
export interface JobStatusMessage {
  /** Job id. */
  id: string
  /** Input format. */
  sourceFormat: string
  /** Original file name. */
  name: string
  /** Source-derived title; null while queued. */
  displayName: string | null
  /** Job status. */
  status: JobStatus
  /** Job creation time. */
  createdAt: number
  /** Processing start time. */
  startedAt: number | null
  /** Completion time. */
  finishedAt: number | null
  /** Error message. */
  error: string | null
  /** Log lines. */
  logs: string[]
  /** Most recent log line. */
  lastLog: string | null
  /** Slug of display_name, always *.corpus. */
  resultFilename: string
  /** Archive available for download. */
  downloadReady: boolean
}
