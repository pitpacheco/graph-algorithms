import {useEffect, useRef } from "react";
import { useGraphContext } from "../context/GraphContext";
import { useAnimationContext } from "../context/AnimationContext";

export function useAnimation() {
    const {frames, currentFrameIndex, isPlaying, speed, 
            load, play, pause, stop, next, previous,    
        setCurrentFrameIndex,setIsPlaying, setSpeed } = useAnimationContext();
    const timer = useRef<number | null>(null);
    const {setNodeStates, setEdgeStates} = useGraphContext();
    
    const currentFrame = frames[currentFrameIndex];
    useEffect(()=> {
        if(!currentFrame)
            return;
        setNodeStates(currentFrame.nodeStates);
        setEdgeStates(currentFrame.edgeStates);
    },[currentFrame, setNodeStates, setEdgeStates]);

    useEffect(()=> {
        if (!isPlaying)
            return;
        timer.current = window.setInterval(()=> {
            setCurrentFrameIndex(currentIndex => {
                if (currentIndex >=frames.length -1){
                    setIsPlaying(false);
                    return currentIndex;
                }
                return currentIndex +1;
            });
        }, speed);
        return () => {
            if (timer.current !== null)
                clearInterval(timer.current);
        };
    },[isPlaying, frames, speed, setCurrentFrameIndex, setIsPlaying]);

    
    return {
        frames,
        currentFrameIndex,
        currentFrame,
        isPlaying,
        load,
        play,
        pause,
        stop,
        next,
        previous,
        speed,
        setSpeed,
    }
}