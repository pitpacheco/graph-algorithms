import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import './styles/variables.css'
import './styles/global.css'
import App from './App.tsx'
import "@xyflow/react/dist/style.css";
import { GraphProvider } from './context/GraphContext.tsx'
import { AnimationProvider } from './context/AnimationContext.tsx'

createRoot(document.getElementById('root')!).render(
  <StrictMode>
    <GraphProvider>
        <AnimationProvider>   
            <App />
        </AnimationProvider>
    </GraphProvider>
  </StrictMode>,
)
