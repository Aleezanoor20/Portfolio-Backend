import { Link } from 'react-router-dom'

export default function ProjectCard({ project }) {
  return (
    <article className="kaart">
      <h2>{project.titel}</h2>
      <p>{project.beschrijving}</p>

      <Link to={`/projects/${project.id}`}>Bekijk project</Link>
    </article>
  )
}